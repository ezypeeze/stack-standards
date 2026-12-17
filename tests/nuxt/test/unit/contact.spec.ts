import { describe, expect, it } from 'vitest'

import { contactSchema } from '../../shared/utils/contact'

describe('contactSchema', () => {
  it('rejects a short message', () => {
    expect(contactSchema.safeParse({ email: 'a@b.co', message: 'hi' }).success).toBe(false)
  })
})
