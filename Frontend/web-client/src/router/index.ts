import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router';
import HomeView from '../pages/HomePage.vue';
import TenantLayout from '../layouts/TenantLayout.vue';
import TenantHomeView from '../pages/TenantHomeView.vue';
import CourseLayout from '../layouts/CourseLayout.vue';
import CourseOverviewView from '../pages/CourseOverviewView.vue';
import ModuleOverviewView from '../pages/ModuleOverviewView.vue';
import ArticleView from '../pages/ArticleView.vue';

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'home',
    component: HomeView,
  },
  {
    path: '/:tenantDomain',
    component: TenantLayout,
    children: [
      {
        path: '',
        name: 'tenant-home',
        component: TenantHomeView,
      },
      {
        path: 'courses/:courseId',
        component: CourseLayout,
        children: [
          {
            path: '',
            name: 'course-overview',
            component: CourseOverviewView,
          },
          {
            path: 'modules/:moduleId',
            children: [
              {
                path: '',
                name: 'module-overview',
                component: ModuleOverviewView,
              },
              {
                path: 'articles/:articleId',
                name: 'article',
                component: ArticleView,
              },
            ],
          },
        ],
      },
    ],
  },
];

export const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;