<script setup lang="ts">
import { ref } from "vue";

const emit = defineEmits<{
  create: [payload: { code: string; name: string; description?: string }];
}>();

const code = ref("");
const name = ref("");
const description = ref("");

function onSubmit() {
  if (!code.value.trim() || !name.value.trim()) return;
  emit("create", {
    code: code.value.trim().toUpperCase(),
    name: name.value.trim(),
    description: description.value.trim() || undefined,
  });
  code.value = "";
  name.value = "";
  description.value = "";
}
</script>

<template>
  <form @submit.prevent="onSubmit" style="display: flex; flex-wrap: wrap; gap: 0.5rem; margin-bottom: 1.5rem;">
    <input v-model="code" placeholder="Código (ej: PRJ-02)" required style="width: 150px; padding: 0.45rem;" />
    <input v-model="name" placeholder="Nombre del proyecto..." required style="flex: 1; min-width: 200px; padding: 0.45rem;" />
    <input v-model="description" placeholder="Descripción breve..." style="flex: 2; min-width: 220px; padding: 0.45rem;" />
    <button type="submit" style="padding: 0.45rem 0.9rem; cursor: pointer;">+ Nuevo Proyecto</button>
  </form>
</template>