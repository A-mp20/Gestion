<script setup lang="ts">
import { onMounted, ref } from "vue";
import type { ProjectDetailResponse, ProjectSummary } from "./types/project";

const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5164"; // Ajusta al puerto de tu dotnet run

const summaries = ref<ProjectSummary[]>([]);
const selectedDetail = ref<ProjectDetailResponse | null>(null);
const loading = ref(true);
const error = ref<string | null>(null);

async function loadProjects() {
  loading.value = true;
  error.value = null;
  try {
    const res = await fetch(`${API_URL}/api/projects`);
    if (!res.ok) throw new Error("No se pudieron obtener los proyectos.");
    const data: ProjectSummary[] = await res.json();
    summaries.value = data;

    if (data.length > 0) {
      await selectProject(data[0].id);
    }
  } catch (err) {
    error.value = err instanceof Error ? err.message : "Error desconocido";
  } finally {
    loading.value = false;
  }
}

async function selectProject(id: string) {
  const res = await fetch(`${API_URL}/api/projects/${id}`);
  if (res.ok) {
    selectedDetail.value = await res.json();
  }
}

function formatDate(iso: string | null) {
  if (!iso) return "Por definir";
  return new Date(iso).toLocaleDateString("es-CO", {
    year: "numeric",
    month: "short",
    day: "numeric",
  });
}

onMounted(loadProjects);
</script>

<template>
  <main style="max-width: 1000px; margin: 0 auto; padding: 2rem; font-family: system-ui, sans-serif;">
    <h1>ProjectHub — Gestión de Proyectos</h1>

    <p v-if="loading">Cargando proyectos...</p>
    <p v-else-if="error" style="color: #dc2626;">{{ error }}</p>

    <template v-else>
      <!-- Tarjetas de resumen (ProjectSummaryDto) -->
      <section style="display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 1rem; margin-bottom: 2rem;">
        <article
          v-for="item in summaries"
          :key="item.id"
          @click="selectProject(item.id)"
          style="border: 1px solid #cbd5e1; border-radius: 10px; padding: 1rem; cursor: pointer;"
        >
          <div style="display: flex; justify-content: space-between; font-size: 0.85rem; opacity: 0.75;">
            <strong>{{ item.code }}</strong>
            <span>{{ item.status }}</span>
          </div>
          <h2 style="margin: 0.4rem 0; font-size: 1.15rem;">{{ item.name }}</h2>

          <!-- Barra de progreso -->
          <div style="background: #e2e8f0; height: 10px; border-radius: 999px; overflow: hidden; margin: 0.6rem 0;">
            <div
              :style="{ width: `${item.progressPercentage}%`, height: '100%', background: '#2563eb' }"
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
      </section>

      <!-- Detalle del proyecto seleccionado -->
      <section v-if="selectedDetail" style="border-top: 1px solid #cbd5e1; padding-top: 1.5rem; display: grid; gap: 1.5rem;">
        <div>
          <h2>Detalle: {{ selectedDetail.project.name }} ({{ selectedDetail.project.code }})</h2>
          <p>{{ selectedDetail.project.description }}</p>
        </div>

        <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(260px, 1fr)); gap: 1rem;">
          <!-- Integrantes -->
          <div>
            <h3>Integrantes</h3>
            <ul>
              <li v-for="m in selectedDetail.project.members" :key="m.id">
                <strong>{{ m.fullName }}</strong> — {{ m.role }} ({{ m.dailyHoursAllocation }}h/día)
              </li>
            </ul>
          </div>

          <!-- Integraciones con otros proyectos -->
          <div>
            <h3>Proyectos Integrados</h3>
            <ul>
              <li v-for="link in selectedDetail.project.linkedProjects" :key="link.id">
                <strong>{{ link.targetProjectCode }}</strong> ({{ link.relationType }})
                <span v-if="link.endpointOrReference"> — {{ link.endpointOrReference }}</span>
              </li>
            </ul>
          </div>
        </div>

        <!-- Actividades -->
        <div>
          <h3>Actividades</h3>
          <ul>
            <li v-for="t in selectedDetail.project.tasks" :key="t.id">
              <strong>{{ t.title }}</strong> — {{ t.status }} · {{ t.completionPercentage }}% ({{ t.estimatedHours }}h)
              <span v-if="t.assignedMemberName"> · Asignado: {{ t.assignedMemberName }}</span>
            </li>
          </ul>
        </div>

        <!-- Notas -->
        <div>
          <h3>Notas</h3>
          <ul>
            <li v-for="n in selectedDetail.project.notes" :key="n.id">
              <strong>{{ n.author }}:</strong> {{ n.content }}
            </li>
          </ul>
        </div>
      </section>
    </template>
  </main>
</template>