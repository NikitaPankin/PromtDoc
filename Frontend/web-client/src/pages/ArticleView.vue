<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { useRoute } from 'vue-router';
import { api } from '../services/api';
import type { ArticlePageDto } from '../types/DtoTypes';

const route = useRoute();
const article = ref<ArticlePageDto | null>(null);
const loading = ref(true);

const articleId = computed(() => route.params.articleId as string);

async function loadArticle() {
  loading.value = true;
  article.value = null;

  const { data } = await api.get<ArticlePageDto>(`/articles/${articleId.value}`);
  article.value = data;
  loading.value = false;
};

onMounted(loadArticle);

watch(articleId, loadArticle, { immediate: true });
</script>

<template>
  <div v-if="loading" class="loader-container">
    <BSpinner label="Loading..." />
  </div>

  <article v-else-if="article">
    <h1 class="mb-3">{{ article.title }}</h1>
    <p class="lead">{{ article.introduction }}</p>

    <BCard
      v-for="block in article.blocks"
      :key="block.id"
      class="mb-3"
    >
      <template #header>
        <strong>{{ block.heading }}</strong>
      </template>

      <p class="mb-2">{{ block.text }}</p>

      <pre v-if="block.example" class="mb-0"><code>{{ block.example }}</code></pre>
    </BCard>

    <BCard v-if="article.summary">
      <template #header>
        <strong>Summary</strong>
      </template>
      <p class="mb-0">{{ article.summary }}</p>
    </BCard>

    <BCard v-if="article.links.length" class="mt-3">
      <template #header>
        <strong>Links</strong>
      </template>

      <ul class="mb-0">
        <li v-for="link in article.links" :key="link.id">
          <a :href="link.url" target="_blank" rel="noreferrer">{{ link.url }}</a>
        </li>
      </ul>
    </BCard>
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