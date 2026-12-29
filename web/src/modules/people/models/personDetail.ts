import type { DocumentStatus, PersonRole, PersonStatus } from '@/shared/models/personListItem'
import type { ServiceType } from '@/shared/models/serviceType'

/** `PersonDetail` of `GET /api/people/{id}` (api-reference, BC-08). */
export interface PersonDetail {
  id: string
  fullName: string
  documentType: PersonDocumentType | null
  documentNumber: string | null
  phone: string | null
  role: PersonRole
  licenceNumber: string | null
  licenceCategories: LicenceCategory[]
  licenceStatus: DocumentStatus
  note: string | null
  status: PersonStatus
  isGenericClient: boolean
  assignments: PersonAssignment[]
  documents: PersonDocument[]
}

export type PersonDocumentType = 'CitizenshipCard' | 'ForeignerCard' | 'Passport' | 'TaxId'

export interface LicenceCategory {
  category: string
  expiryDate: string | null
  status: DocumentStatus
}

export interface PersonAssignment {
  assignmentId: string
  vehicleId: string
  plate: string
  municipalityName: string
  service: ServiceType
  makeName: string
  lineName: string
  coverPhotoId: string | null
  role: 'MainDriver' | 'RelayDriver' | 'Helper'
  validFrom: string
  /** Null = current. */
  validTo: string | null
}

export interface PersonDocument {
  documentId: string
  type: UploadedDocumentType
  uploadedAt: string
  isCurrent: boolean
}

/** What a person's photo can be: their cédula or their driving licence. */
export type UploadedDocumentType = 'IdentityCard' | 'DrivingLicence'

/** Body of `POST /api/people` and `PUT /api/people/{id}`; editing replaces every field. */
export interface PersonInput {
  fullName: string
  documentType: PersonDocumentType | null
  documentNumber: string | null
  phone: string | null
  role: PersonRole
  licenceNumber: string | null
  licenceCategories: { category: string; expiryDate: string | null }[]
  note: string | null
}

/** `201` of `POST /api/people/{id}/document`: applied in one step; a differing field keeps the typed value. */
export interface PersonDocumentUpload {
  document: PersonDocument
  differences: DocumentDifference[]
  person: PersonDetail
}

export interface DocumentDifference {
  field: 'fullName' | 'documentNumber' | 'licenceNumber' | 'licenceCategories'
  typedValue: string | null
  readValue: string | null
}
