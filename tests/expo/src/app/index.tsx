import { useRouter } from 'expo-router'

import { Greeting } from '@/components/greeting'

export default function HomeRoute() {
  const router = useRouter()

  return <Greeting name="Ana" onPress={() => router.setParams({ greeted: 'yes' })} />
}
