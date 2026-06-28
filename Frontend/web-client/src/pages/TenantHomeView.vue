<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { RouterLink, useRoute } from 'vue-router';
import { api } from '../services/api';
import type { TenantPageDto } from '../types/DtoTypes';

const route = useRoute();
const tenant = ref<TenantPageDto | null>(null);
const loading = ref(true);

const tenantDomain = computed(() => route.params.tenantDomain as string);

onMounted(async () => {
  const { data } = await api.get<TenantPageDto>(`/tenants/${tenantDomain.value}`);
  tenant.value = data;
  loading.value = false;
});
</script>

<template>
  <BContainer fluid class="py-3">
    <BCard v-if="loading">
      <BCardBody>Loading...</BCardBody>
    </BCard>

    <BCard v-else-if="tenant">
      <template #header>
        <strong>{{ tenant.domain }}</strong>
      </template>

      <h5 class="mb-3">Courses</h5>

      <BListGroup>
        <BListGroupItem v-for="course in tenant.courses" :key="course.id">
          <RouterLink :to="`/${tenant.domain}/courses/${course.id}`">{{ course.title }}</RouterLink>
        </BListGroupItem>
      </BListGroup>
    </BCard>
  </BContainer>
</template>