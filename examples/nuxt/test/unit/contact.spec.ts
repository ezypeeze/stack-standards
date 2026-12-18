import { describe, expect, it } from 'vitest'

import { contactSchema } from '../../shared/utils/contact'

describe('contactSchema', () => {
  it('rejects a short message with its i18n key', () => {
    const result = contactSchema.safeParse({ email: 'a@b.co', message: 'hi' })

    expect(result.error?.issues[0]?.message).toBe('contact.errors.message')
  })

  it('trims the message', () => {
    expect(contactSchema.parse({ email: 'a@b.co', message: '  long enough text ' }).message).toBe(
      'long enough text',
    )
  })
})
