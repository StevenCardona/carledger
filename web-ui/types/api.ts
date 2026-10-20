export interface IApiMessage {
  code: string;
  text: string;
}

export interface IApiEnvelope<T> {
  data: T | null;
  messages: IApiMessage[];
  statusCode: number;
}
