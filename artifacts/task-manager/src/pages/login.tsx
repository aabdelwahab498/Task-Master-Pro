import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useLogin } from "@workspace/api-client-react";
import { Link, useLocation } from "wouter";
import { toast } from "sonner";
import { Zap, Languages } from "lucide-react";

import { Button } from "@/components/ui/button";
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { persistSession } from "@/lib/session";
import { useI18n } from "@/lib/i18n";

const DEMO_EMAIL = "demo@example.com";
const DEMO_PASSWORD = "demo1234";

const loginSchema = z.object({
  email: z.string().email(),
  password: z.string().min(1),
});
type LoginFormValues = z.infer<typeof loginSchema>;

export default function Login() {
  const [, setLocation] = useLocation();
  const { t, toggleLang, isRTL } = useI18n();
  const loginMutation = useLogin();

  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { email: "", password: "" },
  });

  const fillDemo = () => {
    form.setValue("email", DEMO_EMAIL);
    form.setValue("password", DEMO_PASSWORD);
  };

  const onSubmit = (data: LoginFormValues) => {
    loginMutation.mutate(
      { data },
      {
        onSuccess: (res) => {
          persistSession(res);
          toast.success(t("loginSuccess"));
          setLocation("/dashboard");
        },
        onError: (err) => {
          toast.error(err.message || t("loginFailed"));
        },
      },
    );
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-muted/40 p-4">
      <Card className="w-full max-w-md shadow-xl border-border/50">
        <CardHeader className="space-y-2 text-center pb-6 relative">
          {/* Language toggle */}
          <Button
            type="button"
            variant="ghost"
            size="sm"
            onClick={toggleLang}
            className="absolute top-2 end-2 gap-1.5 text-muted-foreground hover:text-foreground text-xs px-2 h-8"
          >
            <Languages className="w-3.5 h-3.5" />
            {t("switchLang")}
          </Button>
          <CardTitle className="text-3xl font-bold tracking-tight text-primary">
            {t("loginTitle")}
          </CardTitle>
          <CardDescription className="text-base">{t("loginSubtitle")}</CardDescription>
        </CardHeader>
        <CardContent>
          {/* Demo banner */}
          <div className="mb-6 rounded-lg border border-primary/20 bg-primary/5 p-3">
            <div className="flex items-start justify-between gap-3">
              <div className="min-w-0">
                <p className="text-xs font-semibold text-primary mb-1">{t("demoAccount")}</p>
                <p className="text-xs text-muted-foreground font-mono">{DEMO_EMAIL}</p>
                <p className="text-xs text-muted-foreground font-mono">{DEMO_PASSWORD}</p>
              </div>
              <Button
                type="button"
                size="sm"
                variant="outline"
                className="shrink-0 h-8 text-xs border-primary/30 text-primary hover:bg-primary/10"
                onClick={fillDemo}
              >
                <Zap className="w-3 h-3 me-1" />
                {t("fillIn")}
              </Button>
            </div>
          </div>

          <Form {...form}>
            <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-5">
              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{t("emailLabel")}</FormLabel>
                    <FormControl>
                      <Input
                        placeholder={t("emailPlaceholder")}
                        type="email"
                        dir="ltr"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="password"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{t("passwordLabel")}</FormLabel>
                    <FormControl>
                      <Input
                        placeholder={t("passwordPlaceholder")}
                        type="password"
                        dir="ltr"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <Button type="submit" className="w-full" disabled={loginMutation.isPending}>
                {loginMutation.isPending ? t("signingIn") : t("signIn")}
              </Button>
            </form>
          </Form>

          <div className="mt-8 text-center text-sm text-muted-foreground">
            {t("noAccount")}{" "}
            <Link href="/register" className="font-medium text-primary hover:underline transition-all">
              {t("signUp")}
            </Link>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
