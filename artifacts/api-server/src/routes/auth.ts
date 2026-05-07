import { Router } from "express";
import bcrypt from "bcryptjs";
import { db } from "@workspace/db";
import { usersTable } from "@workspace/db";
import { eq } from "drizzle-orm";
import { generateToken } from "../lib/auth.js";
import { RegisterBody, LoginBody } from "@workspace/api-zod";

const router = Router();

router.post("/auth/register", async (req, res) => {
  const parse = RegisterBody.safeParse(req.body);
  if (!parse.success) {
    res.status(400).json({ message: "Validation error", errors: parse.error.flatten().fieldErrors });
    return;
  }
  const { username, email, password } = parse.data;

  const existing = await db.select().from(usersTable).where(eq(usersTable.email, email.toLowerCase())).limit(1);
  if (existing.length > 0) {
    res.status(409).json({ message: "Email already in use." });
    return;
  }

  const passwordHash = await bcrypt.hash(password, 12);
  const [user] = await db.insert(usersTable).values({
    username,
    email: email.toLowerCase(),
    passwordHash,
  }).returning();

  const { token, expiresAt } = generateToken({ userId: user.id, username: user.username, email: user.email });
  res.status(201).json({ token, userId: user.id, username: user.username, email: user.email, expiresAt });
});

router.post("/auth/login", async (req, res) => {
  const parse = LoginBody.safeParse(req.body);
  if (!parse.success) {
    res.status(400).json({ message: "Validation error", errors: parse.error.flatten().fieldErrors });
    return;
  }
  const { email, password } = parse.data;

  const [user] = await db.select().from(usersTable).where(eq(usersTable.email, email.toLowerCase())).limit(1);
  if (!user) {
    res.status(401).json({ message: "Invalid email or password." });
    return;
  }

  const valid = await bcrypt.compare(password, user.passwordHash);
  if (!valid) {
    res.status(401).json({ message: "Invalid email or password." });
    return;
  }

  const { token, expiresAt } = generateToken({ userId: user.id, username: user.username, email: user.email });
  res.status(200).json({ token, userId: user.id, username: user.username, email: user.email, expiresAt });
});

export default router;
