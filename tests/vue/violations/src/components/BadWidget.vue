<template>
  <div @click="open = !open">
    <img src="/logo.png">
    <a href="https://example.org" target="_blank">out</a>
    <button @click="reload">reload</button>
    <span class="p-2 p-4 text-gray-550"></span>
    <p v-html="html"></p>
    <input ref="input" placeholder="Name">
    <li v-for="item in items" v-if="item.visible" :key="item.id">{{ item.name }}</li>
  </div>
</template>

<script setup lang="ts">
import { useQuery } from '@tanstack/vue-query'
import { ref, watch } from 'vue'

const props = withDefaults(defineProps<{ id: string; items?: any[]; html?: string }>(), {
  items: () => [],
  html: '',
})
const emit = defineEmits(['save'])
const input = ref<HTMLInputElement | null>(null)
const open = ref(false)

function reload() {
  fetch('/api/x')
}

watch(props.id, () => reload())

const { data } = useQuery({
  queryKey: ['widget'],
  queryFn: () => fetch(`/api/widget/${props.id}`).then((r) => r.json()),
})
const total: number = 'many'
</script>
