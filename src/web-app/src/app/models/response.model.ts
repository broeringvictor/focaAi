export type Response<T> = {
    isSuccess: boolean;
    message?: string;
    statusCode?: number;
    data?: T;
}