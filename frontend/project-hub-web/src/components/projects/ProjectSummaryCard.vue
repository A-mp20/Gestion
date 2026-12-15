<script setup lang="ts">
import type { ProjectSummary } from "../../types/project";
import { formatDate } from "../../utils/formatters";

defineProps<{
  item: ProjectSummary;
  selected?: boolean;
}>();

defineEmits<{
  select: [id: string];
}>();
</script>

<template>
  <article
    @click="$emit('select', item.id)"
    :style="{
      border: selected ? '2px solid #3b82f6' : '1px solid #475569',
      borderRadius: '10px',
      padding: '1rem',
      cursor: 'pointer',
    }"
  >
    <div style="display: flex; justify-content: space-between; font-size: 0.85rem; opacity: 0.8;">
      <strong>{{ item.code }}</strong>
      <span>{{ item.status }}</span>
    </div>
    <h2 style="margin: 0.4rem 0; font-size: 1.15rem;">{{ item.name }}</h2>

    <div style="background: #334155; height: 10px; border-radius: 999px; overflow: hidden; margin: 0.6rem 0;">
      <div
        :style="{
          width: `${item.progressPercentage}%`,
          height: '100%',
          background: '#3b82f6',
          transition: 'width 0.25s',
        }"
      />
    </div>

    <p style="margin: 0.25rem 0; font-size: 0.9rem;">
      Avance: <strong>{{ item.progressPercentage }}%</strong> · Restan: <strong>{{ item.remainingHours }}h</strong>
    </p>
    <p style="margin: 0.25rem 0; font-size: 0.85rem; opacity: 0.85;">
      Estimado fin: <strong>{{ formatDate(item.estimatedCompletionDate) }}</strong>
    </p>
    <p style="margin: 0.5rem 0 0; font-size: 0.82rem; opacity: 0.8;">
      {{ item.membersCount }} integrantes · {{ item.tasksCount }} tareas · {{ item.notesCount }} notas · {{ item.linkedProjectsCount }} vínculos
    </p>
  </article>
</template>