<script setup lang="ts">
import { useQuery } from '@tanstack/vue-query'

import { upstreamToken } from '../../server/utils/upstream'

const props = withDefaults(defineProps<{ html?: string }>(), { html: '' })

const width = process.client ? window.innerWidth : 0
const apiKey = process.env.API_KEY
const products = await $fetch('/api/products')
const count: number = 'many'

definePageMeta({ title: props.html })

useQuery({ queryKey: ['x'], queryFn: () => upstreamToken() })
</script>

<template>
  <div @click="() => {}">
    <img src="/logo.png">
    <p class="text-gray-500" v-html="html"></p>
    <span>{{ width }} {{ apiKey }} {{ products.length }} {{ count }}</span>
  </div>
</template>
