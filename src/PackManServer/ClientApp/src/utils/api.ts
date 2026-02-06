/* eslint-disable */
/* tslint:disable */
// @ts-nocheck
/*
 * ---------------------------------------------------------------
 * ## THIS FILE WAS GENERATED VIA SWAGGER-TYPESCRIPT-API        ##
 * ##                                                           ##
 * ## AUTHOR: acacode                                           ##
 * ## SOURCE: https://github.com/acacode/swagger-typescript-api ##
 * ---------------------------------------------------------------
 */

export enum EnumStorageClassKind {
  Local = 1,
}

export enum EnumApiResponseStatus {
  Success = 200,
  Failure = 400,
  Unauthorized = 401,
  Forbidden = 403,
  NotFound = 404,
  InvalidData = 406,
  Error = 500,
}

export type ApiResponseOfGuid = ApiResponse & {
  /** @format guid */
  data?: string;
};

export interface ApiResponse {
  succeeded?: boolean;
  status?: EnumApiResponseStatus;
  messages?: string[];
}

export interface UpdateUserRequest {
  fullName?: string;
  email?: string;
  active?: boolean;
}

export type ApiResponseOfGetUserResponse = ApiResponse & {
  data?: GetUserResponse | null;
};

export interface GetUserResponse {
  /** @format guid */
  id?: string;
}

export type GetUserRequest = object;

export type ApiResponseOfIEnumerableOfGetUserListResponse = ApiResponse & {
  data?: GetUserListResponse[] | null;
};

export interface GetUserListResponse {
  /** @format guid */
  id?: string;
}

export type DeleteUserRequest = object;

export interface CreateUserRequest {
  userName?: string;
  fullName?: string;
  password?: string;
  email?: string;
  active?: boolean;
}

export interface UpdateStorageClassRequest {
  localPath?: string | null;
}

export type ApiResponseOfGetStorageClassResponse = ApiResponse & {
  data?: GetStorageClassResponse | null;
};

export interface GetStorageClassResponse {
  /** @format guid */
  id?: string;
  name?: string;
  kind?: EnumStorageClassKind;
  localPath?: string | null;
}

export type GetStorageClassRequest = object;

export type DeleteStorageClassRequest = object;

export interface CreateStorageClassRequest {
  name?: string;
  kind?: EnumStorageClassKind;
  localDataDirectory?: string | null;
}

export interface UpdateRepositoryRequest {
  remoteUrl?: string;
  isFlat?: boolean;
  isPublic?: boolean;
  distributions?: string[];
}

export type ApiResponseOfGetRepositoryResponse = ApiResponse & {
  data?: GetRepositoryResponse | null;
};

export interface GetRepositoryResponse {
  /** @format guid */
  id?: string;
  name?: string;
  remoteUrl?: string;
  isFlat?: boolean;
  isPublic?: boolean;
}

export type GetRepositoryRequest = object;

export type ApiResponseOfListOfGetRepositoryListResponse = ApiResponse & {
  data?: GetRepositoryListResponse[] | null;
};

export interface GetRepositoryListResponse {
  /** @format guid */
  id?: string;
  name?: string;
  remoteUrl?: string;
  isFlat?: boolean;
  isPublic?: boolean;
  distributions?: string[];
}

export type ApiResponseOfGetArtifactTreeResponse = ApiResponse & {
  data?: GetArtifactTreeResponse | null;
};

export interface GetArtifactTreeResponse {
  files?: FileTree;
}

export interface FileTree {
  name?: string;
  isDirectory?: boolean;
  nodes?: FileTree[];
}

export type GetArtifactTreeRequest = object;

export type DeleteRepositoryRequest = object;

export interface CreateRepositoryRequest {
  name?: string;
  remoteUrl?: string;
  isFlat?: boolean;
  isPublic?: boolean;
  /** @format guid */
  storageClassId?: string;
  distributions?: string[];
}

export type ApiResponseOfLoginResponse = ApiResponse & {
  data?: LoginResponse | null;
};

export interface LoginResponse {
  token?: string;
  /** @format date-time */
  validUntil?: string;
}

export interface LoginRequest {
  userNameOrEmail?: string;
  password?: string;
}

export type ApiResponseOfGetCurrentUserResponse = ApiResponse & {
  data?: GetCurrentUserResponse | null;
};

export interface GetCurrentUserResponse {
  /** @format guid */
  id?: string;
  userName?: string;
  email?: string;
  phoneNumber?: string;
}
