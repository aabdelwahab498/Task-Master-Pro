import { useState } from "react";
import { useLocation } from "wouter";
import { useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import {
  useGetTasks,
  useGetTaskStats,
  useCreateTask,
  useUpdateTask,
  useDeleteTask,
  useCompleteTask,
  useLogoutAll,
  getGetTasksQueryKey,
  getGetTaskStatsQueryKey,
} from "@workspace/api-client-react";
import type { TaskItem, TaskStatus, TaskPriority } from "@workspace/api-client-react";
import { clearSession, getStoredUser } from "@/lib/session";
import { useI18n } from "@/lib/i18n";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Skeleton } from "@/components/ui/skeleton";
import { Tabs, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { Checkbox } from "@/components/ui/checkbox";
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from "@/components/ui/dialog";
import { Form, FormControl, FormField, FormItem, FormLabel, FormMessage } from "@/components/ui/form";
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from "@/components/ui/alert-dialog";
import { Progress } from "@/components/ui/progress";
import { Separator } from "@/components/ui/separator";
import { LogOut, Moon, Sun, Plus, Pencil, Trash2, Calendar, CheckCircle2, Clock, Languages } from "lucide-react";
import { format } from "date-fns";
import { arSA, enUS } from "date-fns/locale";

// ── Form schemas ──────────────────────────────────────────────────────────────

const quickAddSchema = z.object({
  title: z.string().min(1).max(200),
  priority: z.enum(["low", "medium", "high"]),
});

const editTaskSchema = z.object({
  title: z.string().min(1).max(200),
  description: z.string().optional().nullable(),
  status: z.enum(["pending", "in_progress", "completed"]),
  priority: z.enum(["low", "medium", "high"]),
  dueDate: z.string().optional().nullable(),
});

type QuickAddValues = z.infer<typeof quickAddSchema>;
type EditTaskValues = z.infer<typeof editTaskSchema>;

// ── Badges ────────────────────────────────────────────────────────────────────

function PriorityBadge({ priority }: { priority: TaskPriority }) {
  const { t } = useI18n();
  const map: Record<TaskPriority, string> = {
    low: "bg-blue-100 text-blue-800 dark:bg-blue-900/30 dark:text-blue-300",
    medium: "bg-amber-100 text-amber-800 dark:bg-amber-900/30 dark:text-amber-300",
    high: "bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-300",
  };
  const labels: Record<TaskPriority, string> = {
    low: t("low"),
    medium: t("medium"),
    high: t("high"),
  };
  return (
    <Badge variant="outline" className={`${map[priority]} border-0 shadow-none font-medium`}>
      {labels[priority]}
    </Badge>
  );
}

function StatusBadge({ status }: { status: TaskStatus }) {
  const { t } = useI18n();
  const map: Record<TaskStatus, string> = {
    pending: "bg-slate-100 text-slate-800 dark:bg-slate-800 dark:text-slate-300",
    in_progress: "bg-indigo-100 text-indigo-800 dark:bg-indigo-900/30 dark:text-indigo-300",
    completed: "bg-emerald-100 text-emerald-800 dark:bg-emerald-900/30 dark:text-emerald-300",
  };
  const labels: Record<TaskStatus, string> = {
    pending: t("statusPending"),
    in_progress: t("statusInProgress"),
    completed: t("statusCompleted"),
  };
  return (
    <Badge variant="outline" className={`${map[status]} border-0 shadow-none font-medium`}>
      {labels[status]}
    </Badge>
  );
}

// ── Dashboard ─────────────────────────────────────────────────────────────────

export default function Dashboard() {
  const [, setLocation] = useLocation();
  const queryClient = useQueryClient();
  const { t, toggleLang, lang } = useI18n();
  const user = getStoredUser();
  const dateLocale = lang === "ar" ? arSA : enUS;

  const [filter, setFilter] = useState<TaskStatus | "all">("all");
  const [isDark, setIsDark] = useState(() => localStorage.getItem("tm_dark") === "true");
  const [editingTask, setEditingTask] = useState<TaskItem | null>(null);
  const [deletingTaskId, setDeletingTaskId] = useState<number | null>(null);

  // ── Mutations ───────────────────────────────────────────────────────────────

  const logoutAllMutation = useLogoutAll();
  const createTask = useCreateTask();
  const updateTask = useUpdateTask();
  const deleteTask = useDeleteTask();
  const completeTask = useCompleteTask();

  // ── Queries ─────────────────────────────────────────────────────────────────

  const queryParams = filter === "all" ? {} : { status: filter };
  const { data: tasksData, isLoading: isLoadingTasks } = useGetTasks(queryParams);
  const { data: statsData, isLoading: isLoadingStats } = useGetTaskStats();

  const invalidateQueries = () => {
    queryClient.invalidateQueries({ queryKey: getGetTasksQueryKey() });
    queryClient.invalidateQueries({ queryKey: getGetTaskStatsQueryKey() });
  };

  // ── Handlers ────────────────────────────────────────────────────────────────

  const toggleTheme = () => {
    const newDark = !isDark;
    setIsDark(newDark);
    localStorage.setItem("tm_dark", newDark.toString());
    document.documentElement.classList.toggle("dark", newDark);
  };

  const handleLogout = () => {
    const refreshToken = localStorage.getItem("tm_refresh_token");
    const doLogout = () => {
      clearSession();
      queryClient.clear();
      setLocation("/login");
    };
    if (refreshToken) {
      logoutAllMutation.mutate(undefined, { onSuccess: doLogout, onError: doLogout });
    } else {
      doLogout();
    }
  };

  // ── Forms ───────────────────────────────────────────────────────────────────

  const quickAddForm = useForm<QuickAddValues>({
    resolver: zodResolver(quickAddSchema),
    defaultValues: { title: "", priority: "medium" },
  });

  const onQuickAdd = (data: QuickAddValues) => {
    createTask.mutate(
      { data },
      {
        onSuccess: () => { quickAddForm.reset(); invalidateQueries(); toast.success(t("taskCreated")); },
        onError: (err) => toast.error(err.message || t("taskCreateFailed")),
      },
    );
  };

  const editForm = useForm<EditTaskValues>({
    resolver: zodResolver(editTaskSchema),
    defaultValues: { title: "", description: "", status: "pending", priority: "medium", dueDate: "" },
  });

  const openEdit = (task: TaskItem) => {
    setEditingTask(task);
    editForm.reset({
      title: task.title,
      description: task.description || "",
      status: task.status,
      priority: task.priority,
      dueDate: task.dueDate ? new Date(task.dueDate).toISOString().split("T")[0] : "",
    });
  };

  const onEditSave = (data: EditTaskValues) => {
    if (!editingTask) return;
    updateTask.mutate(
      { id: editingTask.id, data },
      {
        onSuccess: () => { setEditingTask(null); invalidateQueries(); toast.success(t("taskUpdated")); },
        onError: (err) => toast.error(err.message || t("taskUpdateFailed")),
      },
    );
  };

  const confirmDelete = () => {
    if (!deletingTaskId) return;
    deleteTask.mutate(
      { id: deletingTaskId },
      {
        onSuccess: () => { setDeletingTaskId(null); invalidateQueries(); toast.success(t("taskDeleted")); },
        onError: (err) => toast.error(err.message || t("taskDeleteFailed")),
      },
    );
  };

  const handleCompleteToggle = (task: TaskItem) => {
    if (task.status === "completed") {
      updateTask.mutate(
        { id: task.id, data: { status: "pending" } },
        {
          onSuccess: () => { invalidateQueries(); toast.success(t("taskMarkedPending")); },
          onError: (err) => toast.error(err.message),
        },
      );
    } else {
      completeTask.mutate(
        { id: task.id },
        {
          onSuccess: () => { invalidateQueries(); toast.success(t("taskCompleted")); },
          onError: (err) => toast.error(err.message),
        },
      );
    }
  };

  // ── Render ──────────────────────────────────────────────────────────────────

  return (
    <div className="min-h-screen flex flex-col bg-background">
      {/* Header */}
      <header className="border-b bg-card sticky top-0 z-10">
        <div className="container mx-auto px-4 h-16 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <div className="w-8 h-8 rounded-lg bg-primary flex items-center justify-center text-primary-foreground font-bold shadow-sm">
              <CheckCircle2 className="w-5 h-5" />
            </div>
            <h1 className="text-xl font-bold tracking-tight">{t("appName")}</h1>
          </div>
          <div className="flex items-center gap-1 sm:gap-2">
            <span className="text-sm font-medium text-muted-foreground hidden sm:inline-block">
              {t("hello")}, {user.username}
            </span>
            {/* Language toggle */}
            <Button
              variant="ghost"
              size="sm"
              onClick={toggleLang}
              className="gap-1.5 text-muted-foreground hover:text-foreground text-xs px-2"
            >
              <Languages className="h-4 w-4" />
              <span className="hidden sm:inline">{t("switchLang")}</span>
            </Button>
            <Button variant="ghost" size="icon" onClick={toggleTheme}>
              {isDark ? <Sun className="h-5 w-5" /> : <Moon className="h-5 w-5" />}
            </Button>
            <Button
              variant="ghost"
              size="icon"
              onClick={handleLogout}
              disabled={logoutAllMutation.isPending}
              className="text-muted-foreground hover:text-destructive"
            >
              <LogOut className="h-5 w-5" />
            </Button>
          </div>
        </div>
      </header>

      <main className="flex-1 container mx-auto px-4 py-8 max-w-5xl">
        {/* Overview */}
        <div className="mb-8">
          <h2 className="text-2xl font-bold mb-4">{t("overview")}</h2>
          {isLoadingStats ? (
            <div className="grid grid-cols-2 md:grid-cols-5 gap-4">
              {[1, 2, 3, 4, 5].map((i) => <Skeleton key={i} className="h-24 rounded-xl" />)}
            </div>
          ) : statsData ? (
            <div className="grid grid-cols-2 md:grid-cols-5 gap-4">
              <Card className="shadow-sm border-border/60 hover-elevate">
                <CardHeader className="p-4 pb-2"><CardTitle className="text-sm font-medium text-muted-foreground">{t("totalTasks")}</CardTitle></CardHeader>
                <CardContent className="p-4 pt-0"><div className="text-3xl font-bold">{statsData.total}</div></CardContent>
              </Card>
              <Card className="shadow-sm border-border/60 hover-elevate">
                <CardHeader className="p-4 pb-2"><CardTitle className="text-sm font-medium text-emerald-600 dark:text-emerald-400">{t("completed")}</CardTitle></CardHeader>
                <CardContent className="p-4 pt-0"><div className="text-3xl font-bold">{statsData.completed}</div></CardContent>
              </Card>
              <Card className="shadow-sm border-border/60 hover-elevate">
                <CardHeader className="p-4 pb-2"><CardTitle className="text-sm font-medium text-slate-600 dark:text-slate-400">{t("pending")}</CardTitle></CardHeader>
                <CardContent className="p-4 pt-0"><div className="text-3xl font-bold">{statsData.pending}</div></CardContent>
              </Card>
              <Card className="shadow-sm border-border/60 hover-elevate">
                <CardHeader className="p-4 pb-2"><CardTitle className="text-sm font-medium text-indigo-600 dark:text-indigo-400">{t("inProgress")}</CardTitle></CardHeader>
                <CardContent className="p-4 pt-0"><div className="text-3xl font-bold">{statsData.inProgress}</div></CardContent>
              </Card>
              <Card className="shadow-sm border-border/60 hover-elevate">
                <CardHeader className="p-4 pb-2"><CardTitle className="text-sm font-medium text-red-600 dark:text-red-400">{t("overdue")}</CardTitle></CardHeader>
                <CardContent className="p-4 pt-0"><div className="text-3xl font-bold">{statsData.overdue}</div></CardContent>
              </Card>
              <div className="col-span-2 md:col-span-5 mt-2">
                <div className="flex justify-between items-center mb-2 text-sm text-muted-foreground font-medium">
                  <span>{t("completionRate")}</span>
                  <span>{statsData.completionRate}%</span>
                </div>
                <Progress value={statsData.completionRate} className="h-2" />
              </div>
            </div>
          ) : null}
        </div>

        <Separator className="my-8" />

        {/* Task list header */}
        <div className="flex flex-col md:flex-row justify-between items-start md:items-center mb-6 gap-4">
          <h2 className="text-2xl font-bold">{t("tasks")}</h2>
          <Tabs value={filter} onValueChange={(val) => setFilter(val as TaskStatus | "all")} className="w-full md:w-auto">
            <TabsList className="grid grid-cols-4 w-full md:w-[400px]">
              <TabsTrigger value="all">{t("filterAll")}</TabsTrigger>
              <TabsTrigger value="pending">{t("filterPending")}</TabsTrigger>
              <TabsTrigger value="in_progress">{t("filterActive")}</TabsTrigger>
              <TabsTrigger value="completed">{t("filterDone")}</TabsTrigger>
            </TabsList>
          </Tabs>
        </div>

        {/* Quick-add */}
        <Card className="mb-6 border-primary/20 shadow-sm bg-primary/5">
          <CardContent className="p-4">
            <Form {...quickAddForm}>
              <form onSubmit={quickAddForm.handleSubmit(onQuickAdd)} className="flex flex-col sm:flex-row gap-3">
                <FormField
                  control={quickAddForm.control}
                  name="title"
                  render={({ field }) => (
                    <FormItem className="flex-1 space-y-0">
                      <FormControl>
                        <Input placeholder={t("taskPlaceholder")} className="bg-background border-border/50" {...field} />
                      </FormControl>
                    </FormItem>
                  )}
                />
                <FormField
                  control={quickAddForm.control}
                  name="priority"
                  render={({ field }) => (
                    <FormItem className="w-full sm:w-[160px] space-y-0">
                      <Select onValueChange={field.onChange} defaultValue={field.value}>
                        <FormControl>
                          <SelectTrigger className="bg-background border-border/50">
                            <SelectValue placeholder={t("priorityLabel")} />
                          </SelectTrigger>
                        </FormControl>
                        <SelectContent>
                          <SelectItem value="low">{t("priorityLow")}</SelectItem>
                          <SelectItem value="medium">{t("priorityMedium")}</SelectItem>
                          <SelectItem value="high">{t("priorityHigh")}</SelectItem>
                        </SelectContent>
                      </Select>
                    </FormItem>
                  )}
                />
                <Button type="submit" disabled={createTask.isPending} className="w-full sm:w-auto shadow-sm">
                  <Plus className="w-4 h-4 me-2" /> {t("addTask")}
                </Button>
              </form>
            </Form>
          </CardContent>
        </Card>

        {/* Task list */}
        <div className="space-y-3">
          {isLoadingTasks ? (
            Array(4).fill(0).map((_, i) => <Skeleton key={i} className="h-24 w-full rounded-xl" />)
          ) : tasksData?.tasks && tasksData.tasks.length > 0 ? (
            tasksData.tasks.map((task) => (
              <Card
                key={task.id}
                className={`transition-all hover-elevate border-border/60 ${
                  task.status === "completed" ? "opacity-60 bg-muted/30" : "bg-card"
                }`}
              >
                <CardContent className="p-4 flex items-start gap-4">
                  <div className="pt-1">
                    <Checkbox
                      checked={task.status === "completed"}
                      onCheckedChange={() => handleCompleteToggle(task)}
                      className={`h-5 w-5 rounded-full border-2 transition-all ${
                        task.status === "completed"
                          ? "border-primary bg-primary text-primary-foreground"
                          : "border-muted-foreground"
                      }`}
                    />
                  </div>
                  <div className="flex-1 min-w-0">
                    <div className="flex flex-col sm:flex-row sm:items-center gap-2 mb-1">
                      <h3 className={`font-semibold text-lg truncate ${task.status === "completed" ? "line-through text-muted-foreground" : ""}`}>
                        {task.title}
                      </h3>
                      <div className="flex items-center gap-2 shrink-0">
                        <PriorityBadge priority={task.priority} />
                        <StatusBadge status={task.status} />
                      </div>
                    </div>
                    {task.description && (
                      <p className="text-muted-foreground text-sm mb-3 line-clamp-2">{task.description}</p>
                    )}
                    <div className="flex items-center gap-4 text-xs text-muted-foreground font-medium">
                      {task.dueDate && (
                        <div className="flex items-center gap-1.5">
                          <Calendar className="w-3.5 h-3.5" />
                          <span>{format(new Date(task.dueDate), "MMM d, yyyy", { locale: dateLocale })}</span>
                        </div>
                      )}
                      <div className="flex items-center gap-1.5">
                        <Clock className="w-3.5 h-3.5" />
                        <span>{t("createdOn")} {format(new Date(task.createdAt), "MMM d", { locale: dateLocale })}</span>
                      </div>
                    </div>
                  </div>
                  <div className="flex flex-col gap-2 shrink-0">
                    <Button
                      variant="ghost" size="sm"
                      onClick={() => openEdit(task)}
                      className="h-8 px-2 text-muted-foreground hover:text-foreground"
                    >
                      <Pencil className="w-4 h-4 me-1.5" /> {t("edit")}
                    </Button>
                    <Button
                      variant="ghost" size="sm"
                      onClick={() => setDeletingTaskId(task.id)}
                      className="h-8 px-2 text-muted-foreground hover:text-destructive hover:bg-destructive/10"
                    >
                      <Trash2 className="w-4 h-4 me-1.5" /> {t("delete")}
                    </Button>
                  </div>
                </CardContent>
              </Card>
            ))
          ) : (
            <div className="text-center py-16 px-4 bg-muted/20 rounded-xl border border-dashed border-border">
              <div className="w-16 h-16 bg-muted rounded-full flex items-center justify-center mx-auto mb-4">
                <CheckCircle2 className="w-8 h-8 text-muted-foreground" />
              </div>
              <h3 className="text-lg font-semibold mb-2">{t("noTasksTitle")}</h3>
              <p className="text-muted-foreground mb-6 max-w-md mx-auto">
                {filter === "all" ? t("noTasksAll") : t("noTasksFiltered").replace("{filter}", filter.replace("_", " "))}
              </p>
            </div>
          )}
        </div>
      </main>

      {/* Edit dialog */}
      <Dialog open={!!editingTask} onOpenChange={(open) => !open && setEditingTask(null)}>
        <DialogContent className="sm:max-w-[500px]">
          <DialogHeader><DialogTitle>{t("editTask")}</DialogTitle></DialogHeader>
          <Form {...editForm}>
            <form onSubmit={editForm.handleSubmit(onEditSave)} className="space-y-4 py-4">
              <FormField control={editForm.control} name="title" render={({ field }) => (
                <FormItem>
                  <FormLabel>{t("titleLabel")}</FormLabel>
                  <FormControl><Input {...field} /></FormControl>
                  <FormMessage />
                </FormItem>
              )} />
              <FormField control={editForm.control} name="description" render={({ field }) => (
                <FormItem>
                  <FormLabel>{t("descriptionLabel")}</FormLabel>
                  <FormControl><Input {...field} value={field.value || ""} /></FormControl>
                  <FormMessage />
                </FormItem>
              )} />
              <div className="grid grid-cols-2 gap-4">
                <FormField control={editForm.control} name="status" render={({ field }) => (
                  <FormItem>
                    <FormLabel>{t("statusLabel")}</FormLabel>
                    <Select onValueChange={field.onChange} defaultValue={field.value}>
                      <FormControl><SelectTrigger><SelectValue /></SelectTrigger></FormControl>
                      <SelectContent>
                        <SelectItem value="pending">{t("statusPending")}</SelectItem>
                        <SelectItem value="in_progress">{t("statusInProgress")}</SelectItem>
                        <SelectItem value="completed">{t("statusCompleted")}</SelectItem>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )} />
                <FormField control={editForm.control} name="priority" render={({ field }) => (
                  <FormItem>
                    <FormLabel>{t("priorityLabel")}</FormLabel>
                    <Select onValueChange={field.onChange} defaultValue={field.value}>
                      <FormControl><SelectTrigger><SelectValue /></SelectTrigger></FormControl>
                      <SelectContent>
                        <SelectItem value="low">{t("low")}</SelectItem>
                        <SelectItem value="medium">{t("medium")}</SelectItem>
                        <SelectItem value="high">{t("high")}</SelectItem>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )} />
              </div>
              <FormField control={editForm.control} name="dueDate" render={({ field }) => (
                <FormItem>
                  <FormLabel>{t("dueDateLabel")}</FormLabel>
                  <FormControl><Input type="date" dir="ltr" {...field} value={field.value || ""} /></FormControl>
                  <FormMessage />
                </FormItem>
              )} />
              <DialogFooter className="pt-4">
                <Button type="button" variant="outline" onClick={() => setEditingTask(null)}>{t("cancel")}</Button>
                <Button type="submit" disabled={updateTask.isPending}>{t("save")}</Button>
              </DialogFooter>
            </form>
          </Form>
        </DialogContent>
      </Dialog>

      {/* Delete confirmation */}
      <AlertDialog open={!!deletingTaskId} onOpenChange={(open) => !open && setDeletingTaskId(null)}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t("deleteTitle")}</AlertDialogTitle>
            <AlertDialogDescription>{t("deleteDesc")}</AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>{t("cancel")}</AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmDelete}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              {t("confirmDelete")}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
