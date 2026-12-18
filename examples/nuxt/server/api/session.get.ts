export default defineEventHandler((event) => ({
  userName: getCookie(event, 'session-user') ?? null,
}))
