import { Link } from "wouter";
import { useI18n } from "@/lib/i18n";
import { Button } from "@/components/ui/button";
import { AlertCircle } from "lucide-react";

export default function NotFound() {
  const { t } = useI18n();
  return (
    <div className="min-h-screen flex flex-col items-center justify-center gap-4 text-center p-8 bg-background">
      <AlertCircle className="w-16 h-16 text-muted-foreground" />
      <h1 className="text-5xl font-bold text-primary">404</h1>
      <h2 className="text-2xl font-semibold">{t("notFound")}</h2>
      <p className="text-muted-foreground">{t("notFoundDesc")}</p>
      <Button asChild className="mt-2">
        <Link href="/">{t("goHome")}</Link>
      </Button>
    </div>
  );
}
