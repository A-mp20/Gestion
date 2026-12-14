<script setup lang="ts">
import type { ProjectDetailResponse } from "../types/project.ts";
import MembersAndLinksPanel from "../seleccionado/MembersAndLinksPanel.vue";
import NotesSection from "../formularios/NotesSection.vue";
import TasksSection from "../formularios/TasksSection.vue";

defineProps<{
  detail: ProjectDetailResponse;
}>();

const emit = defineEmits<{
  addTask: [payload: { title: string; assignedMemberName: string | null; estimatedHours: number; completionPercentage: number }];
  changeTaskProgress: [taskId: string, percent: number];
  addNote: [payload: { author: string; content: string }];
  addMember: [payload: { fullName: string; role: string; dailyHoursAllocation: number }];
  addLink: [payload: { targetProjectCode: string; relationType: string; endpointOrReference: string | null }];
}>();
</script>

<template>
  <section style="border-top: 1px solid #475569; padding-top: 1.5rem; display: grid; gap: 2rem;">
    <div>
      <h2>Detalle: {{ detail.project.name }} ({{ detail.project.code }})</h2>
      <p>{{ detail.project.description }}</p>
    </div>

    <MembersAndLinksPanel
      :members="detail.project.members"
      :linked-projects="detail.project.linkedProjects"
      @add-member="emit('addMember', $event)"
      @add-link="emit('addLink', $event)"
    />

    <TasksSection
      :tasks="detail.project.tasks"
      @add-task="emit('addTask', $event)"
      @change-progress="(taskId, pct) => emit('changeTaskProgress', taskId, pct)"
    />

    <NotesSection
      :notes="detail.project.notes"
      @add-note="emit('addNote', $event)"
    />
  </section>
</template>