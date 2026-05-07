export type Lang = "en" | "ar";

export const translations = {
  en: {
    // Common
    appName: "Task Manager",
    save: "Save Changes",
    cancel: "Cancel",
    delete: "Delete",
    edit: "Edit",
    loading: "Loading…",

    // Language toggle
    switchLang: "عربي",

    // Auth
    loginTitle: "Task Manager",
    loginSubtitle: "Welcome back to your workspace",
    registerTitle: "Task Manager",
    registerSubtitle: "Create your account to get started",
    emailLabel: "Email",
    emailPlaceholder: "you@example.com",
    passwordLabel: "Password",
    passwordPlaceholder: "••••••••",
    usernameLabel: "Username",
    usernamePlaceholder: "johndoe",
    signIn: "Sign in",
    signingIn: "Signing in…",
    createAccount: "Create account",
    creatingAccount: "Creating account…",
    noAccount: "Don't have an account?",
    signUp: "Sign up",
    haveAccount: "Already have an account?",
    loginSuccess: "Login successful",
    loginFailed: "Failed to login",
    registerSuccess: "Account created successfully",
    registerFailed: "Failed to create account",

    // Demo banner
    demoAccount: "Demo account",
    fillIn: "Fill in",

    // Dashboard – header
    hello: "Hello",
    logout: "Logout",

    // Dashboard – overview
    overview: "Overview",
    totalTasks: "Total",
    completed: "Completed",
    pending: "Pending",
    inProgress: "In Progress",
    overdue: "Overdue",
    completionRate: "Completion Rate",

    // Dashboard – task list
    tasks: "Tasks",
    filterAll: "All",
    filterPending: "Pending",
    filterActive: "Active",
    filterDone: "Done",

    // Quick-add
    taskPlaceholder: "What needs to be done?",
    addTask: "Add Task",
    taskCreated: "Task created",
    taskCreateFailed: "Failed to create task",

    // Priority
    priorityLabel: "Priority",
    priorityLow: "Low Priority",
    priorityMedium: "Medium Priority",
    priorityHigh: "High Priority",
    low: "Low",
    medium: "Medium",
    high: "High",

    // Status
    statusPending: "Pending",
    statusInProgress: "In Progress",
    statusCompleted: "Completed",

    // Task actions
    taskUpdated: "Task updated",
    taskUpdateFailed: "Failed to update task",
    taskDeleted: "Task deleted",
    taskDeleteFailed: "Failed to delete task",
    taskCompleted: "Task completed",
    taskMarkedPending: "Task marked as pending",
    taskCompleteFailed: "Failed to complete task",

    // Edit dialog
    editTask: "Edit Task",
    titleLabel: "Title",
    descriptionLabel: "Description",
    statusLabel: "Status",
    dueDateLabel: "Due Date",

    // Delete dialog
    deleteTitle: "Are you absolutely sure?",
    deleteDesc: "This action cannot be undone. This will permanently delete the task from your account.",
    confirmDelete: "Delete Task",

    // Empty state
    noTasksTitle: "No tasks found",
    noTasksAll: "You're all caught up! Enjoy your free time or add a new task to get started.",
    noTasksFiltered: "There are no {filter} tasks at the moment.",

    // Created label
    createdOn: "Created",

    // Not found
    notFound: "Page Not Found",
    notFoundDesc: "The page you're looking for doesn't exist.",
    goHome: "Go Home",
  },

  ar: {
    // Common
    appName: "مدير المهام",
    save: "حفظ التغييرات",
    cancel: "إلغاء",
    delete: "حذف",
    edit: "تعديل",
    loading: "جارٍ التحميل…",

    // Language toggle
    switchLang: "English",

    // Auth
    loginTitle: "مدير المهام",
    loginSubtitle: "مرحباً بك في مساحة عملك",
    registerTitle: "مدير المهام",
    registerSubtitle: "أنشئ حسابك للبدء",
    emailLabel: "البريد الإلكتروني",
    emailPlaceholder: "example@domain.com",
    passwordLabel: "كلمة المرور",
    passwordPlaceholder: "••••••••",
    usernameLabel: "اسم المستخدم",
    usernamePlaceholder: "johndoe",
    signIn: "تسجيل الدخول",
    signingIn: "جارٍ تسجيل الدخول…",
    createAccount: "إنشاء حساب",
    creatingAccount: "جارٍ إنشاء الحساب…",
    noAccount: "ليس لديك حساب؟",
    signUp: "سجّل الآن",
    haveAccount: "لديك حساب بالفعل؟",
    loginSuccess: "تم تسجيل الدخول بنجاح",
    loginFailed: "فشل تسجيل الدخول",
    registerSuccess: "تم إنشاء الحساب بنجاح",
    registerFailed: "فشل إنشاء الحساب",

    // Demo banner
    demoAccount: "حساب تجريبي",
    fillIn: "تعبئة تلقائية",

    // Dashboard – header
    hello: "مرحباً",
    logout: "تسجيل الخروج",

    // Dashboard – overview
    overview: "نظرة عامة",
    totalTasks: "الإجمالي",
    completed: "مكتملة",
    pending: "معلقة",
    inProgress: "قيد التنفيذ",
    overdue: "متأخرة",
    completionRate: "نسبة الإنجاز",

    // Dashboard – task list
    tasks: "المهام",
    filterAll: "الكل",
    filterPending: "معلقة",
    filterActive: "نشطة",
    filterDone: "مكتملة",

    // Quick-add
    taskPlaceholder: "ما الذي يجب إنجازه؟",
    addTask: "إضافة مهمة",
    taskCreated: "تمت إضافة المهمة",
    taskCreateFailed: "فشل إنشاء المهمة",

    // Priority
    priorityLabel: "الأولوية",
    priorityLow: "أولوية منخفضة",
    priorityMedium: "أولوية متوسطة",
    priorityHigh: "أولوية عالية",
    low: "منخفضة",
    medium: "متوسطة",
    high: "عالية",

    // Status
    statusPending: "معلقة",
    statusInProgress: "قيد التنفيذ",
    statusCompleted: "مكتملة",

    // Task actions
    taskUpdated: "تم تحديث المهمة",
    taskUpdateFailed: "فشل تحديث المهمة",
    taskDeleted: "تم حذف المهمة",
    taskDeleteFailed: "فشل حذف المهمة",
    taskCompleted: "تم إكمال المهمة",
    taskMarkedPending: "تم تحديد المهمة كمعلقة",
    taskCompleteFailed: "فشل إكمال المهمة",

    // Edit dialog
    editTask: "تعديل المهمة",
    titleLabel: "العنوان",
    descriptionLabel: "الوصف",
    statusLabel: "الحالة",
    dueDateLabel: "تاريخ الاستحقاق",

    // Delete dialog
    deleteTitle: "هل أنت متأكد تماماً؟",
    deleteDesc: "لا يمكن التراجع عن هذا الإجراء. سيتم حذف المهمة نهائياً من حسابك.",
    confirmDelete: "حذف المهمة",

    // Empty state
    noTasksTitle: "لا توجد مهام",
    noTasksAll: "أحسنت! لا توجد مهام معلقة. أضف مهمة جديدة للبدء.",
    noTasksFiltered: "لا توجد مهام {filter} في الوقت الحالي.",

    // Created label
    createdOn: "أُنشئت",

    // Not found
    notFound: "الصفحة غير موجودة",
    notFoundDesc: "الصفحة التي تبحث عنها غير موجودة.",
    goHome: "الصفحة الرئيسية",
  },
} as const satisfies Record<Lang, Record<string, string>>;

export type TranslationKey = keyof typeof translations.en;
