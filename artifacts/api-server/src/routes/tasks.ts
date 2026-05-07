import { Router } from "express";
import { db } from "@workspace/db";
import { tasksTable } from "@workspace/db";
import { eq, and, desc } from "drizzle-orm";
import { authMiddleware, type JwtPayload } from "../lib/auth.js";
import { CreateTaskBody, UpdateTaskBody, GetTasksQueryParams } from "@workspace/api-zod";
import type { Request } from "express";

type AuthedRequest = Request & { user: JwtPayload };

const router = Router();

router.use(authMiddleware);

const STATUS_VALUES = ["pending", "in_progress", "completed"] as const;
const PRIORITY_VALUES = ["low", "medium", "high"] as const;

// Stats must come before /:id
router.get("/tasks/stats", async (req, res) => {
  const userId = (req as AuthedRequest).user.userId;
  const tasks = await db.select().from(tasksTable).where(eq(tasksTable.userId, userId));
  const now = new Date();
  const total = tasks.length;
  const completed = tasks.filter(t => t.status === "completed").length;
  const pending = tasks.filter(t => t.status === "pending").length;
  const inProgress = tasks.filter(t => t.status === "in_progress").length;
  const overdue = tasks.filter(t => t.status !== "completed" && t.dueDate && new Date(t.dueDate) < now).length;
  const completionRate = total === 0 ? 0 : (completed / total) * 100;
  res.json({ total, completed, pending, inProgress, overdue, completionRate });
});

router.get("/tasks", async (req, res) => {
  const userId = (req as AuthedRequest).user.userId;
  const parsed = GetTasksQueryParams.safeParse(req.query);
  const status = parsed.success ? parsed.data.status : undefined;
  const priority = parsed.success ? parsed.data.priority : undefined;

  let conditions = [eq(tasksTable.userId, userId)];
  if (status && STATUS_VALUES.includes(status as typeof STATUS_VALUES[number])) {
    conditions.push(eq(tasksTable.status, status));
  }
  if (priority && PRIORITY_VALUES.includes(priority as typeof PRIORITY_VALUES[number])) {
    conditions.push(eq(tasksTable.priority, priority));
  }

  const tasks = await db.select().from(tasksTable)
    .where(and(...conditions))
    .orderBy(desc(tasksTable.createdAt));

  res.json({ tasks, total: tasks.length });
});

router.get("/tasks/:id", async (req, res) => {
  const userId = (req as AuthedRequest).user.userId;
  const id = parseInt(req.params.id);
  if (isNaN(id)) { res.status(400).json({ message: "Invalid task ID" }); return; }

  const [task] = await db.select().from(tasksTable)
    .where(and(eq(tasksTable.id, id), eq(tasksTable.userId, userId))).limit(1);
  if (!task) { res.status(404).json({ message: "Task not found." }); return; }
  res.json(task);
});

router.post("/tasks", async (req, res) => {
  const userId = (req as AuthedRequest).user.userId;
  const parse = CreateTaskBody.safeParse(req.body);
  if (!parse.success) {
    res.status(400).json({ message: "Validation error", errors: parse.error.flatten().fieldErrors });
    return;
  }
  const { title, description, priority, dueDate } = parse.data;
  const [task] = await db.insert(tasksTable).values({
    title,
    description: description ?? null,
    priority: priority ?? "medium",
    dueDate: dueDate ? new Date(dueDate) : null,
    userId,
  }).returning();
  res.status(201).json(task);
});

router.put("/tasks/:id", async (req, res) => {
  const userId = (req as AuthedRequest).user.userId;
  const id = parseInt(req.params.id);
  if (isNaN(id)) { res.status(400).json({ message: "Invalid task ID" }); return; }

  const [existing] = await db.select().from(tasksTable)
    .where(and(eq(tasksTable.id, id), eq(tasksTable.userId, userId))).limit(1);
  if (!existing) { res.status(404).json({ message: "Task not found." }); return; }

  const parse = UpdateTaskBody.safeParse(req.body);
  if (!parse.success) {
    res.status(400).json({ message: "Validation error", errors: parse.error.flatten().fieldErrors });
    return;
  }
  const updates: Partial<typeof tasksTable.$inferInsert> = { updatedAt: new Date() };
  const { title, description, status, priority, dueDate } = parse.data;
  if (title !== undefined) updates.title = title;
  if (description !== undefined) updates.description = description;
  if (status !== undefined) updates.status = status;
  if (priority !== undefined) updates.priority = priority;
  if (dueDate !== undefined) updates.dueDate = dueDate ? new Date(dueDate) : null;

  const [task] = await db.update(tasksTable).set(updates)
    .where(and(eq(tasksTable.id, id), eq(tasksTable.userId, userId))).returning();
  res.json(task);
});

router.delete("/tasks/:id", async (req, res) => {
  const userId = (req as AuthedRequest).user.userId;
  const id = parseInt(req.params.id);
  if (isNaN(id)) { res.status(400).json({ message: "Invalid task ID" }); return; }

  const [existing] = await db.select().from(tasksTable)
    .where(and(eq(tasksTable.id, id), eq(tasksTable.userId, userId))).limit(1);
  if (!existing) { res.status(404).json({ message: "Task not found." }); return; }

  await db.delete(tasksTable).where(and(eq(tasksTable.id, id), eq(tasksTable.userId, userId)));
  res.status(204).send();
});

router.patch("/tasks/:id/complete", async (req, res) => {
  const userId = (req as AuthedRequest).user.userId;
  const id = parseInt(req.params.id);
  if (isNaN(id)) { res.status(400).json({ message: "Invalid task ID" }); return; }

  const [existing] = await db.select().from(tasksTable)
    .where(and(eq(tasksTable.id, id), eq(tasksTable.userId, userId))).limit(1);
  if (!existing) { res.status(404).json({ message: "Task not found." }); return; }

  const [task] = await db.update(tasksTable)
    .set({ status: "completed", updatedAt: new Date() })
    .where(and(eq(tasksTable.id, id), eq(tasksTable.userId, userId))).returning();
  res.json(task);
});

export default router;
