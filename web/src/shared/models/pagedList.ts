/** A page of a list paged in the server (api-reference §1): `?page=1&pageSize=20`. */
export interface PagedList<TItem> {
  items: TItem[]
  page: number
  pageSize: number
  total: number
}
