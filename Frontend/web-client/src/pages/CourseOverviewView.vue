<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { useRoute } from 'vue-router';
import { api } from '../services/api';
import type { CoursePageDto } from '../types/DtoTypes';

const route = useRoute();
const course = ref<CoursePageDto | null>(null);
const loading = ref(true);

const tenantDomain = computed(() => route.params.tenantDomain as string);
const courseId = computed(() => route.params.courseId as string);

async function loadCourse() {
  course.value = null;
  loading.value = true;

  const { data } = await api.get<CoursePageDto>(`/tenants/${tenantDomain.value}/courses/${courseId.value}`);
  course.value = data;
  loading.value = false;
};

onMounted(loadCourse);

watch(courseId, loadCourse, { immediate: true });
</script>

<template>
  <div v-if="loading" class="loader-container">
    <BSpinner label="Loading..." />
  </div>

  <article v-else-if="course">
    <h1 class="mb-3">{{ course.title }}</h1>
    <p class="lead mb-0">{{ course.description }}</p>
  </article>
</template>

<style scoped>
.loader-container {
  height: 60vh;
  display: flex;
  align-items: center;
  justify-content: center;
}
</style>