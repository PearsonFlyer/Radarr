export type ListSyncLevel =
  | 'disabled'
  | 'logOnly'
  | 'keepAndUnmonitor'
  | 'keepAndTag'
  | 'removeAndKeep'
  | 'removeAndDelete';

export default interface ImportListOptionsSettings {
  listSyncLevel: ListSyncLevel;
  listSyncTag: number;
}
