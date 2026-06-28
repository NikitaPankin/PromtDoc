<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { RouterLink } from 'vue-router';
import { api } from '../services/api';
import type { TenantListItemDto } from '../types/DtoTypes';

const tenants = ref<TenantListItemDto[]>([]);
const loading = ref(true);

onMounted(async () => {
  const { data } = await api.get<TenantListItemDto[]>('/tenants');
  tenants.value = data;
  loading.value = false;
});
</script>

<template>
  <BContainer class="py-4">
    <BRow>
      <BCol cols="12" md="8" lg="6">
        <BCard>
          <template #header>
            <div class="d-flex align-items-center justify-content-between">
              <strong>Tenants</strong>
            </div>
          </template>

          <BCardBody v-if="loading">Loading...</BCardBody>

          <BListGroup v-else flush>
            <BListGroupItem v-for="tenant in tenants" :key="tenant.domain">
              <RouterLink :to="`/${tenant.domain}`">{{ tenant.domain }}</RouterLink>
            </BListGroupItem>
          </BListGroup>
        </BCard>
      </BCol>
    </BRow>
  </BContainer>
</template>