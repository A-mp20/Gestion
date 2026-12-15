<script setup lang="ts">
import { ref } from "vue";
import type { TaskItem } from "../../types/project";

defineProps<{
  tasks: TaskItem[];
}>();

const emit = defineEmits<{
  addTask: [
    payload: {
      title: string;
      assignedMemberName: string | null;
      estimatedHours: number;
      completionPercentage: number;
    },
  ];
  changeProgress: [taskId: string, percent: number];
}>();

const title = ref("");
const member = ref("");
const hours = ref(4);
const percent = ref(0);

function onSubmit() {
  if (!title.value.trim()) return;
  emit("addTask", {
    title: title.value.trim(),
    assignedMemberName: member.value.trim() || null,
    estimatedHours: Number(hours.value) || 1,
    completionPercentage: Number(percent.value) || 0,
  });
  title.value = "";
  member.value = "";
  hours.value = 4;
  percent.value = 0;
}
</script>

<template>
  <div style="border: 1px solid #334155; border-radius: 10px; padding: 1.25rem;">
    <h3 style="margin-top: 0;">Actividades</h3>

    <form @submit.prevent="onSubmit" style="display: flex; flex-wrap: wrap; gap: 0.5rem; margin-bottom: 1rem;">
      <input v-model="title" placeholder="Nueva actividad..." required style="flex: 2; min-width: 180px; padding: 0.45rem;" />
      <input v-model="member" placeholder="Responsable (ej: Ana Gómez)" style="flex: 1; min-width: 150px; padding: 0.45rem;" />
      <input v-model.number="hours" type="number" min="0.5" step="0.5" placeholder="Horas" style="width: 80px; padding: 0.45rem;" />
      <input v-model.number="percent" type="number" min="0" max="100" placeholder="%" style="width: 70px; padding: 0.45rem;" />
      <button type="submit" style="padding: 0.45rem 0.9rem; cursor: pointer;">Agregar</button>
    </form>

    <ul style="display: grid; gap: 0.6rem; padding-left: 1.2rem;">
      <li v-for="t in tasks" :key="t.id">
        <strong>{{ t.title }}</strong> — {{ t.status }} · <strong>{{ t.completionPercentage }}%</strong> ({{ t.estimatedHours }}h)
        <span v-if="t.assignedMemberName"> · Asignado: {{ t.assignedMemberName }}</span>
        <span style="margin-left: 0.6rem; display: inline-flex; gap: 0.25rem;">
          <button type="button" @click="$emit('changeProgress', t.id, 0)" style="font-size: 0.75rem; cursor: pointer;">0%</button>
          <button type="button" @click="$emit('changeProgress', t.id, 50)" style="font-size: 0.75rem; cursor: pointer;">50%</button>
          <button type="button" @click="$emit('changeProgress', t.id, 100)" style="font-size: 0.75rem; cursor: pointer;">100%</button>
        </span>
      </li>
    </ul>
  </div>
</template>