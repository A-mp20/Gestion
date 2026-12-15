<script setup lang="ts">
import { onMounted } from "vue";
import CreateProjectForm from "./components/projects/CreateProjectForm.vue";
import ProjectDetailView from "./components/projects/ProjectDetailView.vue";
import ProjectSummaryCard from "./components/projects/ProjectSummaryCard.vue";
import { useProjects } from "./composables/useProjects";

const {
  summaries,
  selectedDetail,
  loading,
  error,
  loadProjects,
  selectProject,
  addProject,
  addTask,
  changeTaskProgress,
  addNote,
  addMember,
  addLink,
} = useProjects();

onMounted(() => loadProjects());
</script>

<template>
  <main style="max-width: 1040px; margin: 0 auto; padding: 2rem; font-family: system-ui, sans-serif;">
    <h1>ProjectHub — Gestión de Proyectos</h1>

    <CreateProjectForm @create="addProject" />

    <p v-if="loading">Cargando proyectos...</p>

    <template v-else>
      <p v-if="error" style="color: #ef4444;">{{ error }}</p>
      <section style="display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 1rem; margin-bottom: 2rem;">
        <ProjectSummaryCard
          v-for="item in summaries"
          :key="item.id"
          :item="item"
          :selected="selectedDetail?.project.id === item.id"
          @select="selectProject"
        />
      </section>

      <ProjectDetailView
        v-if="selectedDetail"
        :detail="selectedDetail"
        @add-task="addTask"
        @change-task-progress="changeTaskProgress"
        @add-note="addNote"
        @add-member="addMember"
        @add-link="addLink"
      />
    </template>
  </main>
</template>