<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { RouterLink, RouterView, useRoute } from 'vue-router';
import { api } from '../services/api';
import type { TenantPageDto } from '../types/DtoTypes';

const route = useRoute();

const tenant = ref<TenantPageDto | null>(null);
const loading = ref(true);

const tenantCache = new Map<string, TenantPageDto>();

const tenantDomain = computed(() => route.params.tenantDomain as string);

const menuItems = computed(() =>
  tenant.value?.courses.map((course) => ({
    id: course.id,
    to: `/${tenant.value!.domain}/courses/${course.id}`,
    title: course.title,
  })) ?? []
);

async function loadTenant() {
  const domain = tenantDomain.value;
  if (!domain) return;

  loading.value = true;

  const cached = tenantCache.get(domain);
  if (cached) {
    tenant.value = cached;
    loading.value = false;
    return;
  }

  const { data } = await api.get<TenantPageDto>(`/tenants/${domain}`);
  tenant.value = data;
  tenantCache.set(domain, data);
  loading.value = false;
}

onMounted(loadTenant);

watch(tenantDomain, async () => {
  await loadTenant();
});
</script>

<template>
  <div class="authorized-layout">
    <main v-if="tenant">
      <BNavbar toggleable="lg" type="dark" variant="success" class="sticky-top">
        <BNavbarBrand>
          <RouterLink class="nav-link brand-link" :to="`/${tenant.domain}`">
            {{ tenant.domain }}
          </RouterLink>
        </BNavbarBrand>

        <BNavbarToggle target="tenant-nav" />

        <BCollapse id="tenant-nav" is-nav>
          <BNavbarNav class="flex-wrap gap-2">
            <BNavItem
              v-for="item in menuItems"
              :key="item.title"
              :to="`/${tenant.domain}/courses/${item.id}`"
            >
              <b-button variant="info">
                <RouterLink class="nav-link course-link" :to="`/${tenant.domain}/courses/${item.id}`">
                  <i class="bi bi-book me-1"></i>
                  {{ item.title }}
                </RouterLink>
              </b-button>
            </BNavItem>
          </BNavbarNav>
        </BCollapse>
      </BNavbar>

      <div class="content">
        <RouterView />
      </div>
    </main>

    <div v-else-if="loading" class="p-3">
      Loading...
    </div>
  </div>
</template>

<style scoped>
.nav-link {
  display: flex;
  align-items: center;
  color: black;
  text-decoration: none;
}

.course-link:hover,
.brand-link:hover {
  opacity: 0.85;
}

.content {
  padding: 20px;
}

.course-link.router-link-active,
.brand-link.router-link-exact-active {
  font-weight: 700;
  text-decoration: underline;
}
</style>