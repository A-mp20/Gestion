<script setup lang="ts">
import { ref } from "vue";
import type { ProjectNote } from "../../types/project";

defineProps<{
  notes: ProjectNote[];
}>();

const emit = defineEmits<{
  addNote: [payload: { author: string; content: string }];
}>();

const author = ref("");
const content = ref("");

function onSubmit() {
  if (!content.value.trim()) return;
  emit("addNote", {
    author: author.value.trim() || "Equipo",
    content: content.value.trim(),
  });
  author.value = "";
  content.value = "";
}
</script>

<template>
  <div style="border: 1px solid #334155; border-radius: 10px; padding: 1.25rem;">
    <h3 style="margin-top: 0;">Notas de Seguimiento</h3>

    <form @submit.prevent="onSubmit" style="display: flex; flex-wrap: wrap; gap: 0.5rem; margin-bottom: 1rem;">
      <input v-model="author" placeholder="Autor" style="width: 160px; padding: 0.45rem;" />
      <input v-model="content" placeholder="Escribe una nota o acuerdo..." required style="flex: 1; min-width: 220px; padding: 0.45rem;" />
      <button type="submit" style="padding: 0.45rem 0.9rem; cursor: pointer;">Guardar nota</button>
    </form>

    <ul>
      <li v-for="n in notes" :key="n.id">
        <strong>{{ n.author }}:</strong> {{ n.content }}
      </li>
    </ul>
  </div>
</template>