<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { RouterLink, RouterView, useRoute } from 'vue-router';
import { api } from '../services/api';
import type { CoursePageDto, ArticleSummaryDto, ModulePageDto } from '../types/DtoTypes';

const route = useRoute();

const course = ref<CoursePageDto | null>(null);
const loading = ref(true);

const expandedModules = ref<number[]>([]);
const moduleArticles = ref<Record<number, ArticleSummaryDto[]>>({});

const tenantDomain = computed(() => route.params.tenantDomain as string);
const courseId = computed(() => route.params.courseId as string);

function isModuleOpen(moduleId: number) {
  return expandedModules.value.includes(moduleId);
}

async function loadModuleArticles(moduleId: number) {
  if (moduleArticles.value[moduleId]) return;

  const response = await api.get<ModulePageDto>(`/modules/${moduleId}`);
  moduleArticles.value[moduleId] = response.data.articles;
}

async function toggleModule(moduleId: number) {
  const index = expandedModules.value.indexOf(moduleId);

  if (index >= 0) {
    expandedModules.value.splice(index, 1);
    return;
  }

  expandedModules.value.push(moduleId);
  await loadModuleArticles(moduleId);
}

function onModuleClick(moduleId: number) {
  const isOpen = isModuleOpen(moduleId);

  if (!isOpen) {
    toggleModule(moduleId);
  }

}

async function loadCourse() {
  loading.value = true;
  course.value = null;
  expandedModules.value = [];
  moduleArticles.value = {};

  const response = await api.get<CoursePageDto>(`/tenants/${tenantDomain.value}/courses/${courseId.value}`);
  course.value = response.data;
  loading.value = false;
};

onMounted(loadCourse);

watch(courseId, loadCourse, { immediate: true });
</script>

<template>
  <BContainer fluid class="py-3" v-if="loading">
    <BCard>
      <BCardBody>Loading...</BCardBody>
    </BCard>
  </BContainer>

  <BContainer fluid class="py-3" v-else-if="course">
    <BRow>
      <BCol cols="12" md="3" class="mb-3">
        <BCard>
          <div v-for="module in course.modules" :key="module.id" class="py-1">
            <div class="d-flex align-items-center gap-2">
              <b-button
                variant="link-success"
                @click="toggleModule(module.id)">
                <i class="bi" :class="isModuleOpen(module.id) ? 'bi-caret-down-fill' : 'bi-caret-right-fill'"></i>
              </b-button>

              <RouterLink
                class="module-title flex-grow-1 text-decoration-none"
                @click="onModuleClick(module.id)"
                :to="`/${tenantDomain}/courses/${course.id}/modules/${module.id}`">
                {{ module.title }}
              </RouterLink>
            </div>

            <BListGroup v-show="isModuleOpen(module.id)" flush>
              <BListGroupItem v-for="article in moduleArticles[module.id] || []" :key="article.id">
                <RouterLink
                  :to="`/${tenantDomain}/courses/${course.id}/modules/${module.id}/articles/${article.id}`"
                  class="article-link text-decoration-none d-block small">
                  {{ article.title }}
                </RouterLink>
              </BListGroupItem>
            </BListGroup>
          </div>
        </BCard>
      </BCol>

      <BCol cols="12" md="9">
        <BCard>
          <RouterView />
        </BCard>
      </BCol>
    </BRow>
  </BContainer>
</template>

<style scoped>
.module-title {
  color: black;
}

.module-title:hover {
  color: black;
  text-decoration: underline;
  cursor: pointer;
}

.article-link {
  color: black;
  margin-left: 1rem;
}

.article-link:hover {
  color: black;
  text-decoration: underline;
  cursor: pointer;
}

.bi {
  color: green;
}
</style>