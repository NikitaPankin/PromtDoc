import axios from "axios";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || "https://localhost:32771/api"; //"https://kerchieft-moon-unrankled.ngrok-free.dev/api";
export const api = axios.create({
  baseURL: API_BASE_URL,
  withCredentials: true,
})
/*import {
  mockTenants,
  mockTenantPages,
  mockCourses,
  mockModules,
  mockArticles,
} from '../mockData.ts';

function wait(ms = 300) {
  return new Promise(resolve => setTimeout(resolve, ms));
}

export const api = {
  async get<T>(url: string): Promise<{ data: T }> {
    await wait();

    if (url === '/tenants') {
      return { data: mockTenants as T };
    }

    if (url.startsWith('/articles/')) {
      const id = Number(url.replace('/articles/', ''));
      return { data: mockArticles[id] as T };
    }

    if (url.startsWith('/modules/')) {
      const id = Number(url.replace('/modules/', ''));
      return { data: mockModules[id] as T };
    }

    if (url.includes('/courses/')) {
      const id = Number(url.split('/').pop());
      return { data: mockCourses[id] as T };
    }

    if (url.startsWith('/tenants/')) {
      const domain = url.replace('/tenants/', '');
      return { data: mockTenantPages[domain] as T };
    }

    throw new Error('Unknown API path: ' + url);
  }
};*/