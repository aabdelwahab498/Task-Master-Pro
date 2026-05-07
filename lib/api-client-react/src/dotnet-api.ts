/**
 * React Query hooks for the ASP.NET Core backend.
 * All requests are made via the shared Axios instance (`apiClient`)
 * which automatically injects the Bearer token and handles
 * transparent token refresh on 401 responses.
 */
import { useMutation, useQuery } from "@tanstack/react-query";
import type {
  MutationFunction,
  QueryFunction,
  QueryKey,
  UseMutationOptions,
  UseMutationResult,
  UseQueryOptions,
  UseQueryResult,
} from "@tanstack/react-query";

import { apiClient } from "./axios-client";
import type {
  AuthResponse,
  Comment,
  CommentListResponse,
  CreateCommentRequest,
  CreateTagRequest,
  CreateTaskRequest,
  ErrorResponse,
  GetTasksParams,
  LogoutRequest,
  RefreshTokenRequest,
  Tag,
  TagListResponse,
  TaskItem,
  TaskListResponse,
  UpdateCommentRequest,
  UpdateProfileRequest,
  UpdateTagRequest,
  UserProfile,
} from "./generated/api.schemas";

// ── Helpers ───────────────────────────────────────────────────────────────────

type AwaitedInput<T> = PromiseLike<T> | T;
type Awaited<O> = O extends AwaitedInput<infer T> ? T : never;

async function get<T>(url: string, params?: Record<string, unknown>): Promise<T> {
  const { data } = await apiClient.get<T>(url, { params });
  return data;
}

async function post<T>(url: string, body?: unknown): Promise<T> {
  const { data } = await apiClient.post<T>(url, body);
  return data;
}

async function put<T>(url: string, body?: unknown): Promise<T> {
  const { data } = await apiClient.put<T>(url, body);
  return data;
}

async function patch<T>(url: string, body?: unknown): Promise<T> {
  const { data } = await apiClient.patch<T>(url, body);
  return data;
}

async function del<T = void>(url: string): Promise<T> {
  const { data } = await apiClient.delete<T>(url);
  return data;
}

// ── Auth ──────────────────────────────────────────────────────────────────────

export const refreshTokens = (body: RefreshTokenRequest): Promise<AuthResponse> =>
  post("/api/auth/refresh", body);

export const logout = (body: LogoutRequest): Promise<void> =>
  post("/api/auth/logout", body);

export const logoutAll = (): Promise<void> =>
  post("/api/auth/logout-all");

export const useRefreshTokens = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<AuthResponse, TError, RefreshTokenRequest, TContext>,
): UseMutationResult<AuthResponse, TError, RefreshTokenRequest, TContext> => {
  const mutationFn: MutationFunction<AuthResponse, RefreshTokenRequest> = (body) =>
    refreshTokens(body);
  return useMutation({ mutationKey: ["refreshTokens"], mutationFn, ...options });
};

export const useLogout = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<void, TError, LogoutRequest, TContext>,
): UseMutationResult<void, TError, LogoutRequest, TContext> => {
  const mutationFn: MutationFunction<void, LogoutRequest> = (body) => logout(body);
  return useMutation({ mutationKey: ["logout"], mutationFn, ...options });
};

export const useLogoutAll = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<void, TError, void, TContext>,
): UseMutationResult<void, TError, void, TContext> => {
  const mutationFn: MutationFunction<void, void> = () => logoutAll();
  return useMutation({ mutationKey: ["logoutAll"], mutationFn, ...options });
};

// ── Tasks (extended .NET endpoints) ──────────────────────────────────────────

export const getDotnetTasksQueryKey = (params?: GetTasksParams) =>
  ["/api/tasks", ...(params ? [params] : [])] as const;

export const getDotnetTasks = (params?: GetTasksParams): Promise<TaskListResponse> =>
  get("/api/tasks", params as Record<string, unknown>);

export function useGetDotnetTasks<
  TData = Awaited<ReturnType<typeof getDotnetTasks>>,
  TError = ErrorResponse,
>(
  params?: GetTasksParams,
  options?: {
    query?: UseQueryOptions<Awaited<ReturnType<typeof getDotnetTasks>>, TError, TData>;
  },
): UseQueryResult<TData, TError> & { queryKey: QueryKey } {
  const queryKey = options?.query?.queryKey ?? getDotnetTasksQueryKey(params);
  const queryFn: QueryFunction<Awaited<ReturnType<typeof getDotnetTasks>>> = () =>
    getDotnetTasks(params);
  const queryOptions = { queryKey, queryFn, ...options?.query };
  const query = useQuery(queryOptions) as UseQueryResult<TData, TError> & {
    queryKey: QueryKey;
  };
  return { ...query, queryKey };
}

export const getDotnetTaskQueryKey = (id: number) => [`/api/tasks/${id}`] as const;

export const getDotnetTask = (id: number): Promise<TaskItem> =>
  get(`/api/tasks/${id}`);

export function useGetDotnetTask<
  TData = Awaited<ReturnType<typeof getDotnetTask>>,
  TError = ErrorResponse,
>(
  id: number,
  options?: {
    query?: UseQueryOptions<Awaited<ReturnType<typeof getDotnetTask>>, TError, TData>;
  },
): UseQueryResult<TData, TError> & { queryKey: QueryKey } {
  const queryKey = options?.query?.queryKey ?? getDotnetTaskQueryKey(id);
  const queryFn: QueryFunction<Awaited<ReturnType<typeof getDotnetTask>>> = () =>
    getDotnetTask(id);
  const queryOptions = { queryKey, queryFn, enabled: !!id, ...options?.query };
  const query = useQuery(queryOptions) as UseQueryResult<TData, TError> & {
    queryKey: QueryKey;
  };
  return { ...query, queryKey };
}

// ── Subtasks ──────────────────────────────────────────────────────────────────

export const getSubTasksQueryKey = (taskId: number) =>
  [`/api/tasks/${taskId}/subtasks`] as const;

export const getSubTasks = (taskId: number): Promise<TaskListResponse> =>
  get(`/api/tasks/${taskId}/subtasks`);

export function useGetSubTasks<
  TData = Awaited<ReturnType<typeof getSubTasks>>,
  TError = ErrorResponse,
>(
  taskId: number,
  options?: {
    query?: UseQueryOptions<Awaited<ReturnType<typeof getSubTasks>>, TError, TData>;
  },
): UseQueryResult<TData, TError> & { queryKey: QueryKey } {
  const queryKey = options?.query?.queryKey ?? getSubTasksQueryKey(taskId);
  const queryFn: QueryFunction<Awaited<ReturnType<typeof getSubTasks>>> = () =>
    getSubTasks(taskId);
  const queryOptions = { queryKey, queryFn, enabled: !!taskId, ...options?.query };
  const query = useQuery(queryOptions) as UseQueryResult<TData, TError> & {
    queryKey: QueryKey;
  };
  return { ...query, queryKey };
}

export const useCreateSubTask = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<
    TaskItem,
    TError,
    { parentTaskId: number; data: CreateTaskRequest },
    TContext
  >,
): UseMutationResult<
  TaskItem,
  TError,
  { parentTaskId: number; data: CreateTaskRequest },
  TContext
> => {
  const mutationFn: MutationFunction<
    TaskItem,
    { parentTaskId: number; data: CreateTaskRequest }
  > = ({ parentTaskId, data }) =>
    post(`/api/tasks/${parentTaskId}/subtasks`, data);
  return useMutation({ mutationKey: ["createSubTask"], mutationFn, ...options });
};

// ── Tags ──────────────────────────────────────────────────────────────────────

export const getTagsQueryKey = () => ["/api/tags"] as const;

export const getTags = (): Promise<TagListResponse> => get("/api/tags");

export function useGetTags<
  TData = Awaited<ReturnType<typeof getTags>>,
  TError = ErrorResponse,
>(options?: {
  query?: UseQueryOptions<Awaited<ReturnType<typeof getTags>>, TError, TData>;
}): UseQueryResult<TData, TError> & { queryKey: QueryKey } {
  const queryKey = options?.query?.queryKey ?? getTagsQueryKey();
  const queryFn: QueryFunction<Awaited<ReturnType<typeof getTags>>> = () => getTags();
  const queryOptions = { queryKey, queryFn, ...options?.query };
  const query = useQuery(queryOptions) as UseQueryResult<TData, TError> & {
    queryKey: QueryKey;
  };
  return { ...query, queryKey };
}

export const getTagQueryKey = (id: number) => [`/api/tags/${id}`] as const;

export const getTag = (id: number): Promise<Tag> => get(`/api/tags/${id}`);

export function useGetTag<
  TData = Awaited<ReturnType<typeof getTag>>,
  TError = ErrorResponse,
>(
  id: number,
  options?: {
    query?: UseQueryOptions<Awaited<ReturnType<typeof getTag>>, TError, TData>;
  },
): UseQueryResult<TData, TError> & { queryKey: QueryKey } {
  const queryKey = options?.query?.queryKey ?? getTagQueryKey(id);
  const queryFn: QueryFunction<Awaited<ReturnType<typeof getTag>>> = () => getTag(id);
  const queryOptions = { queryKey, queryFn, enabled: !!id, ...options?.query };
  const query = useQuery(queryOptions) as UseQueryResult<TData, TError> & {
    queryKey: QueryKey;
  };
  return { ...query, queryKey };
}

export const useCreateTag = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<Tag, TError, CreateTagRequest, TContext>,
): UseMutationResult<Tag, TError, CreateTagRequest, TContext> => {
  const mutationFn: MutationFunction<Tag, CreateTagRequest> = (data) =>
    post("/api/tags", data);
  return useMutation({ mutationKey: ["createTag"], mutationFn, ...options });
};

export const useUpdateTag = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<
    Tag,
    TError,
    { id: number; data: UpdateTagRequest },
    TContext
  >,
): UseMutationResult<Tag, TError, { id: number; data: UpdateTagRequest }, TContext> => {
  const mutationFn: MutationFunction<Tag, { id: number; data: UpdateTagRequest }> = ({
    id,
    data,
  }) => put(`/api/tags/${id}`, data);
  return useMutation({ mutationKey: ["updateTag"], mutationFn, ...options });
};

export const useDeleteTag = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<void, TError, { id: number }, TContext>,
): UseMutationResult<void, TError, { id: number }, TContext> => {
  const mutationFn: MutationFunction<void, { id: number }> = ({ id }) =>
    del(`/api/tags/${id}`);
  return useMutation({ mutationKey: ["deleteTag"], mutationFn, ...options });
};

// ── Task ↔ Tag associations ───────────────────────────────────────────────────

export const useApplyTag = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<
    void,
    TError,
    { taskId: number; tagId: number },
    TContext
  >,
): UseMutationResult<void, TError, { taskId: number; tagId: number }, TContext> => {
  const mutationFn: MutationFunction<void, { taskId: number; tagId: number }> = ({
    taskId,
    tagId,
  }) => post(`/api/tasks/${taskId}/tags/${tagId}`);
  return useMutation({ mutationKey: ["applyTag"], mutationFn, ...options });
};

export const useRemoveTag = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<
    void,
    TError,
    { taskId: number; tagId: number },
    TContext
  >,
): UseMutationResult<void, TError, { taskId: number; tagId: number }, TContext> => {
  const mutationFn: MutationFunction<void, { taskId: number; tagId: number }> = ({
    taskId,
    tagId,
  }) => del(`/api/tasks/${taskId}/tags/${tagId}`);
  return useMutation({ mutationKey: ["removeTag"], mutationFn, ...options });
};

// ── Comments ──────────────────────────────────────────────────────────────────

export const getCommentsQueryKey = (taskId: number) =>
  [`/api/tasks/${taskId}/comments`] as const;

export const getComments = (taskId: number): Promise<CommentListResponse> =>
  get(`/api/tasks/${taskId}/comments`);

export function useGetComments<
  TData = Awaited<ReturnType<typeof getComments>>,
  TError = ErrorResponse,
>(
  taskId: number,
  options?: {
    query?: UseQueryOptions<Awaited<ReturnType<typeof getComments>>, TError, TData>;
  },
): UseQueryResult<TData, TError> & { queryKey: QueryKey } {
  const queryKey = options?.query?.queryKey ?? getCommentsQueryKey(taskId);
  const queryFn: QueryFunction<Awaited<ReturnType<typeof getComments>>> = () =>
    getComments(taskId);
  const queryOptions = { queryKey, queryFn, enabled: !!taskId, ...options?.query };
  const query = useQuery(queryOptions) as UseQueryResult<TData, TError> & {
    queryKey: QueryKey;
  };
  return { ...query, queryKey };
}

export const useCreateComment = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<
    Comment,
    TError,
    { taskId: number; data: CreateCommentRequest },
    TContext
  >,
): UseMutationResult<
  Comment,
  TError,
  { taskId: number; data: CreateCommentRequest },
  TContext
> => {
  const mutationFn: MutationFunction<
    Comment,
    { taskId: number; data: CreateCommentRequest }
  > = ({ taskId, data }) => post(`/api/tasks/${taskId}/comments`, data);
  return useMutation({ mutationKey: ["createComment"], mutationFn, ...options });
};

export const useUpdateComment = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<
    Comment,
    TError,
    { taskId: number; commentId: number; data: UpdateCommentRequest },
    TContext
  >,
): UseMutationResult<
  Comment,
  TError,
  { taskId: number; commentId: number; data: UpdateCommentRequest },
  TContext
> => {
  const mutationFn: MutationFunction<
    Comment,
    { taskId: number; commentId: number; data: UpdateCommentRequest }
  > = ({ taskId, commentId, data }) =>
    put(`/api/tasks/${taskId}/comments/${commentId}`, data);
  return useMutation({ mutationKey: ["updateComment"], mutationFn, ...options });
};

export const useDeleteComment = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<
    void,
    TError,
    { taskId: number; commentId: number },
    TContext
  >,
): UseMutationResult<void, TError, { taskId: number; commentId: number }, TContext> => {
  const mutationFn: MutationFunction<void, { taskId: number; commentId: number }> = ({
    taskId,
    commentId,
  }) => del(`/api/tasks/${taskId}/comments/${commentId}`);
  return useMutation({ mutationKey: ["deleteComment"], mutationFn, ...options });
};

// ── User profile ──────────────────────────────────────────────────────────────

export const getProfileQueryKey = () => ["/api/users/me"] as const;

export const getProfile = (): Promise<UserProfile> => get("/api/users/me");

export function useGetProfile<
  TData = Awaited<ReturnType<typeof getProfile>>,
  TError = ErrorResponse,
>(options?: {
  query?: UseQueryOptions<Awaited<ReturnType<typeof getProfile>>, TError, TData>;
}): UseQueryResult<TData, TError> & { queryKey: QueryKey } {
  const queryKey = options?.query?.queryKey ?? getProfileQueryKey();
  const queryFn: QueryFunction<Awaited<ReturnType<typeof getProfile>>> = () =>
    getProfile();
  const queryOptions = { queryKey, queryFn, ...options?.query };
  const query = useQuery(queryOptions) as UseQueryResult<TData, TError> & {
    queryKey: QueryKey;
  };
  return { ...query, queryKey };
}

export const useUpdateProfile = <TError = ErrorResponse, TContext = unknown>(
  options?: UseMutationOptions<UserProfile, TError, UpdateProfileRequest, TContext>,
): UseMutationResult<UserProfile, TError, UpdateProfileRequest, TContext> => {
  const mutationFn: MutationFunction<UserProfile, UpdateProfileRequest> = (data) =>
    patch("/api/users/me", data);
  return useMutation({ mutationKey: ["updateProfile"], mutationFn, ...options });
};
