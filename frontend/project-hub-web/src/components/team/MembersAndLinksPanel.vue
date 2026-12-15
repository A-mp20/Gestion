<script setup lang="ts">
import { ref } from "vue";
import type { LinkedProject, ProjectMember } from "../../types/project";

defineProps<{
  members: ProjectMember[];
  linkedProjects: LinkedProject[];
}>();

const emit = defineEmits<{
  addMember: [payload: { fullName: string; role: string; dailyHoursAllocation: number }];
  addLink: [payload: { targetProjectCode: string; relationType: string; endpointOrReference: string | null }];
}>();

const memberName = ref("");
const memberRole = ref("");
const memberHours = ref(4);

const linkCode = ref("");
const linkType = ref("ConsumesApi");
const linkRef = ref("");

function submitMember() {
  if (!memberName.value.trim()) return;
  emit("addMember", {
    fullName: memberName.value.trim(),
    role: memberRole.value.trim() || "Desarrollador",
    dailyHoursAllocation: Number(memberHours.value) || 4,
  });
  memberName.value = "";
  memberRole.value = "";
  memberHours.value = 4;
}

function submitLink() {
  if (!linkCode.value.trim()) return;
  emit("addLink", {
    targetProjectCode: linkCode.value.trim().toUpperCase(),
    relationType: linkType.value,
    endpointOrReference: linkRef.value.trim() || null,
  });
  linkCode.value = "";
  linkRef.value = "";
}
</script>

<template>
  <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 1rem;">
    <div style="border: 1px solid #334155; border-radius: 10px; padding: 1rem;">
      <h3 style="margin-top: 0;">Integrantes</h3>
      <form @submit.prevent="submitMember" style="display: flex; flex-wrap: wrap; gap: 0.4rem; margin-bottom: 0.75rem;">
        <input v-model="memberName" placeholder="Nombre" required style="flex: 1; min-width: 120px; padding: 0.35rem;" />
        <input v-model="memberRole" placeholder="Rol (ej: QA)" style="width: 110px; padding: 0.35rem;" />
        <input v-model.number="memberHours" type="number" min="0.5" step="0.5" style="width: 65px; padding: 0.35rem;" />
        <button type="submit" style="padding: 0.35rem 0.7rem; cursor: pointer;">+ Agregar</button>
      </form>
      <ul>
        <li v-for="m in members" :key="m.id">
          <strong>{{ m.fullName }}</strong> — {{ m.role }} ({{ m.dailyHoursAllocation }}h/día)
        </li>
      </ul>
    </div>

    <div style="border: 1px solid #334155; border-radius: 10px; padding: 1rem;">
      <h3 style="margin-top: 0;">Proyectos Integrados</h3>
      <form @submit.prevent="submitLink" style="display: flex; flex-wrap: wrap; gap: 0.4rem; margin-bottom: 0.75rem;">
        <input v-model="linkCode" placeholder="Código (ej: ERP-01)" required style="width: 130px; padding: 0.35rem;" />
        <select v-model="linkType" style="padding: 0.35rem;">
          <option value="ConsumesApi">ConsumesApi</option>
          <option value="DependsOn">DependsOn</option>
          <option value="SharesData">SharesData</option>
        </select>
        <input v-model="linkRef" placeholder="Endpoint o ref..." style="flex: 1; min-width: 120px; padding: 0.35rem;" />
        <button type="submit" style="padding: 0.35rem 0.7rem; cursor: pointer;">+ Vincular</button>
      </form>
      <ul>
        <li v-for="link in linkedProjects" :key="link.id">
          <strong>{{ link.targetProjectCode }}</strong> ({{ link.relationType }})
          <span v-if="link.endpointOrReference"> — {{ link.endpointOrReference }}</span>
        </li>
      </ul>
    </div>
  </div>
</template>