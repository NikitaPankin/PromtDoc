<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { useRoute } from 'vue-router';
import { api } from '../services/api';
import type { ModulePageDto } from '../types/DtoTypes';

const route = useRoute();
const moduleData = ref<ModulePageDto | null>(null);
const loading = ref(true);

const moduleId = computed(() => route.params.moduleId as string);

async function loadModule() {
  moduleData.value = null;
  loading.value = true;

  const { data } = await api.get<ModulePageDto>(`/modules/${moduleId.value}`);
  moduleData.value = data;
  loading.value = false;
}

onMounted(loadModule);

watch(moduleId, loadModule, { immediate: true });
</script>

<template>
  <div v-if="loading" class="loader-container">
    <BSpinner label="Loading..." />
  </div>

  <article v-else-if="moduleData">
    <h1 class="mb-3">{{ moduleData.title }}</h1>
    <p class="mb-0">{{ moduleData.description }}</p>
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