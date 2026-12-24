import { getRequestConfig } from 'next-intl/server'
import messages from '../../messages/es.json'

/** next-intl with a single locale: the app is in Spanish (Colombia) and business dates are in America/Bogota. */
export default getRequestConfig(async () => {
  return {
    locale: 'es',
    messages,
    timeZone: 'America/Bogota',
  }
})
