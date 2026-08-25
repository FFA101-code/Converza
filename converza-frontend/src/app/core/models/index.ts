// ============================================================
// Converza Frontend - TypeScript Interfaces / Models
// Matches backend ViewModels for type-safe API communication
// ============================================================

// --- Authentication ---

export interface LoginRequest {
  email: string;
  password: string;
  deviceToken?: string;
}

export interface LogoutRequest {
  userId: number;
  callerAppType: number;
}

export interface LoggedUser {
  fullName: string;
  email: string;
  userId: number;
  userName: string;
  profileImageUrl: string;
  message: string;
  passwordExpiryDate: string;
  isFirstTimeLogin: boolean;
  token: string;
  validTo: string;
  menuAccess: MenuGroup[];
  isSuperAdmin: boolean;
  isPasswordReset: boolean;
  agentRolePermissions: AgentRolePermissions;
}

export interface AgentRolePermissions {
  roleId: number;
  roleName: string;
  listPermissions: AgentPermission[];
}

export interface AgentPermission {
  actionId: number;
  accessLevelCode: number | null;
  accessLevel: string;
}

// --- API Response ---

export interface ApiResponse<T> {
  isSuccess: boolean;
  message: string;
  result: T;
  id?: number;
}

export interface PagedResponse<T> extends ApiResponse<T> {
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  totalRecords: number;
}

export interface PaginationFilter {
  pageNumber: number;
  pageSize: number;
  agentId?: number;
  isAdmin?: boolean;
  status?: number;
  conversationUId?: string;
}

// --- Conversations ---

export interface Files {
  documentName: string;
  url: string;
  type: string;
  icon: string;
}

export interface ConversationVM {
  id: number;
  toUserId: number | null;
  fromUserId: number | null;
  groupId: number | null;
  groupName: string;
  customerId: number;
  customerName: string;
  agentId: number | null;
  sender: string;
  receiver: string;
  content: string;
  type: string;
  forwardedTo: number | null;
  timestamp: string;
  conversationUid: string;
  isFromWidget: boolean | null;
  isPrivate: boolean;
  tiggerevent: number;
  pageId: string;
  pageName: string;
  files: Files[];
  tempChatId: string;
  errorCode: string;
  errorCodeDescription: string;
  isSeen: boolean | null;
  caption: string;
  isRecieved: boolean;
  sendToCustomer: boolean;
}

export interface MessageViewModel {
  toUserId: number | null;
  fromUserId: number | null;
  groupId: number | null;
  conversationId: number;
  content: string;
  timestamp: string;
  customerName: string;
  sender: string;
  receiver: string;
  source: string;
  groupName: string;
  forwardedTo: string | null;
  conversationUid: string;
  childConversationCount: number;
  customerConnectionId: string;
  isAgentReplied: boolean;
  customerId: number;
  customerEmail: string;
  conversationType: string;
  pageId: string;
  pageName: string;
  files: Files[];
  errorCode: string;
  status: number;
  isResolved: boolean | null;
  isSeen: boolean | null;
  count: number;
  caption: string;
  tempChatId: string;
}

// --- Customer ---

export interface CustomerVM {
  id: number;
  fullName: string;
  emailAddress: string;
  contactNo: string;
  cnic: string;
  ipAddress: string;
  createdDate: string | null;
  connectionid: string;
  mobiletoken: string;
}

export interface CustomerChatVM {
  customerId: number | null;
  groupId: number;
  userId: number | null;
  agentId: number | null;
  message: string;
  source: string;
  ipAddress: string;
  conversationUId: string;
  isResolved: boolean;
  connectionId: string;
  isFromWidget: boolean;
  channelid: string;
  type: string;
  documentOrignalname: string;
  documentName: string;
  documentType: string;
  icon: string;
  pageId: string;
  pageName: string;
  tempChatId: string;
  callerAppType: number;
  name: string;
  contactNo: string;
  emailaddress: string;
  cnic: string;
  mobiletoken: string;
  timezone: string;
  caption: string;
}

export interface PrivateChat {
  customerId: number | null;
  agentId: number | null;
  conversationUid: string;
  message: string;
  receiverConnectionId: string;
  receiverName: string;
  isFromWidget: boolean;
  type: string;
  groupId: number | null;
  conversationType: string;
  documentOrignalname: string;
  documentName: string;
  documentType: string;
  icon: string;
  pageId: string;
  pageName: string;
  tempChatId: string;
  timezone: string;
  caption: string;
  conversationDetailId: number;
}

export interface CustomerChatDetailsVM {
  customerId: number | null;
  fullName: string;
  emailAddress: string;
  contactNo: string;
  cnic: string;
  ipAddress: string;
  createdDate: string | null;
  userId: number | null;
  userName: string;
  message: string;
  source: string;
  isResolved: boolean;
  conversationUid: string;
  timezone: string;
}

// --- User Management ---

export interface UserMasterVM {
  userId: number;
  firstName: string;
  lastName: string;
  userName: string;
  password: string;
  contactNo: string;
  contactEmail: string;
  lastLoginDate: string | null;
  userBlocked: boolean | null;
  bolckedDate: string | null;
  isFirstLogin: boolean | null;
  passwordExpiryDate: string | null;
  loginAttemptCount: number | null;
  isActive: boolean;
  userPhoto: string;
  createdBy: number | null;
  createdDate: string | null;
  updatedBy: number | null;
  updatedDate: string | null;
  isSuperAdmin: boolean;
  isPasswordReset: boolean;
}

export interface UserGroupVM {
  groupId: number;
  groupName: string;
  description: string;
  isActive: boolean | null;
  createdBy: number | null;
  createdDate: string | null;
  updateBy: number | null;
  updateDate: string | null;
}

export interface UserRoleVM {
  roleId: number;
  role: string;
  description: string;
  isActive: boolean;
  createdBy: number | null;
  createdDate: string | null;
  updatedBy: number | null;
  updatedDate: string | null;
}

export interface ConversationsCountVM {
  newCount: number;
  assignedCount: number;
  resolvedCount: number;
  allAssignedCount: number;
}

export interface ConversationStatus {
  agentId: number;
  agentName: string;
  conversationUid: string;
  groupName: string;
  status: number;
  conversationId: number;
  callerAppType: number;
}

export interface ConversationStatusVM {
  customerId: number;
  agentName: string;
  conversationUid: string;
  notifyMessage: string;
  timestamp: string;
  isResolved: boolean | null;
  conversationId: number;
  tempChatId: string;
}

export interface IndicateTyping {
  conversationUId: string;
  name: string;
  id: number;
  isFromWidget: boolean;
  callerAppType: number;
}

export interface ReadReceiptVM {
  conversationUId: string;
  conversationDetailId: number;
  tempChatId: string;
  isSeen: boolean;
  id: number;
  callerAppType: number;
}

// --- Menu ---

export interface MenuGroup {
  menu: Menu[];
}

export interface Menu {
  icon: string;
  name: string;
  url: string;
  childMenu: Menu[];
  isGlobalAccess: boolean;
  isGroupAccess: boolean;
  actionId: number;
}

// --- Topics ---

export interface TopicsVM {
  topicId: number;
  groupId: number;
  groupName: string;
  botId: number;
  name: string;
  message: string;
  isGroupAssigned: boolean;
  topicVisibility: number;
  customText: string;
  isTriggerBot: boolean;
  botSchedule: number;
  isActive: boolean | null;
  errorCode: number;
}

// --- Business Hours ---

export interface BusinessVM {
  businessId: number;
  name: string;
  description: string;
  offlineMessage: string;
  onlineMessage: string;
  is_active: boolean;
  businessDays: BusinessDay[];
}

export interface BusinessDay {
  day_index: number;
  is_active: boolean;
  businessHours: BusinessHour[];
}

export interface BusinessHour {
  start_time: number | null;
  end_time: number | null;
}

export interface ValidBusinessHourVM {
  message: string;
  isOnline: boolean;
}

// --- Organization ---

export interface OrganizationVM {
  id: number;
  orgName: string;
  email: string;
  phone: string;
  address: string;
  displayname: string;
  timezone: string;
  orgcolor: string;
  logo: string;
  errorCode: number;
  chatResolvedMessage: string;
}

// --- Channel ---

export interface ChannelVM {
  channelid: string;
  channelname: string;
  channelsource: number | null;
  configId: string;
}

// --- Facebook Pages ---

export interface FbPageVM {
  id: number;
  pageId: string;
  pageName: string;
  accessToken: string;
  createdOn: string;
  createdBy: number;
  isActive: boolean | null;
  userId: string;
}

// --- SignalR Listeners ---

export interface EngageListener {
  userId: number;
  agentName: string;
  customerId: number;
  conversationUId: string;
}

export interface AssignedConversationNotify {
  conversationId: number;
  customerId: number;
  conversationUId: string;
  groupId: number;
  previousGroupId: number | null;
  groupName: string;
  agentName: string;
  notifyMessage: string;
  timestamp: string;
  agentId: number;
}

export interface UnSeenConversation {
  unSeenConversationlist: UnSeenDataModel[];
}

export interface UnSeenDataModel {
  conversationUId: string;
  count: number;
}

export interface ChatGroupChangedVM {
  notifyMessage: string;
  conversationId: number;
  conversationUid: string;
  tempChatId: string;
  conversationDetailId: number;
  groupId: number;
  previousGroupId: number;
  customerId: number;
  groupName: string;
  timestamp: string;
}

// --- User Group Mapping ---

export interface GroupUserMappingVM {
  userId: number;
  password: string;
  firstName: string;
  lastName: string;
  contactNo: string;
  email: string;
  isActive: boolean;
  roleId: number | null;
  roleName: string | null;
  groupsList: GroupItem[];
}

export interface GroupItem {
  groupId: number;
  groupName: string;
}

// --- FCM ---

export interface FcmConfigurationVM {
  id: number;
  senderid: string;
  serverkey: string;
  iscustomer: boolean;
  apptype: string;
  notificationsCount: number;
}

// --- Permissions ---

export interface PermissionsVM {
  roleId: number;
  role: string;
  description: string;
  listPermissions: Permission[];
}

export interface Permission {
  actionId: number;
  name: string;
  description: string;
  accesslevelCode: number;
  childActions: ChildAction[];
}

export interface ChildAction {
  parentId: number;
  actionId: number;
  name: string;
  description: string;
  accesslevelCode: number;
}

// --- Change Password ---

export interface ChangePasswordVM {
  userId: number;
  newPassword: string;
  confirmNewPassword: string;
}

// --- User Role Mapping ---

export interface UserRoleMappingVM {
  roleId: number;
  roleName: string;
  listmappedUsers: MappedUser[];
}

export interface MappedUser {
  userId: number;
  userName: string;
}

// --- Users Group ---

export interface UsersGroupVM {
  groupsList: GroupItem[];
  usersList: UserItem[];
}

export interface UserItem {
  userId: number;
  firstName: string;
  lastName: string;
}

// --- Group Agents ---

export interface GroupAgentsVM {
  agentId: number;
  firstName: string;
  lastName: string;
}

// --- Channel Group (used by Channel controller) ---

export interface ChannelGroupVM {
  id: string;
  name: string;
  source: number;
}

// --- Upload Documents ---

export interface UploadDocumentsVM {
  documentName: string;
  documentOrignalname: string;
  documentType: string;
  icon: string;
  url: string;
  errorCode: number;
}

// ============================================================
// Phase 2-6 Features
// ============================================================

// --- Analytics ---

export interface DashboardSummaryVM {
  totalConversations: number;
  activeConversations: number;
  resolvedConversations: number;
  unassignedConversations: number;
  totalCustomers: number;
  totalAgents: number;
  avgCsat: number;
  avgResolutionMinutes: number;
  last30DaysTrend: ConversationTrendVM[];
  channelBreakdown: ChannelReportVM[];
}

export interface AgentPerformanceVM {
  agentId: number;
  agentName: string;
  assignedConversations: number;
  resolvedConversations: number;
  avgFirstResponseMinutes: number;
  avgResolutionMinutes: number;
  csatAverage: number;
}

export interface ConversationTrendVM {
  date: string;
  newConversations: number;
  resolvedConversations: number;
}

export interface TagReportVM {
  tagId: number;
  tagName: string;
  color: string;
  conversationCount: number;
}

export interface ChannelReportVM {
  channel: string;
  count: number;
  percentage: number;
}

export interface HourlyVolumeVM {
  hour: number;
  count: number;
}

// --- Knowledge Base ---

export interface KnowledgeBaseCategoryVM {
  id: number;
  name: string;
  description: string;
  icon: string;
  sortOrder: number;
  isActive: boolean;
  articleCount: number;
}

export interface KnowledgeBaseArticleVM {
  id: number;
  categoryId: number;
  categoryName: string;
  title: string;
  content: string;
  slug: string;
  viewCount: number;
  isPublished: boolean;
  createdByName: string;
  createdOn: string;
  updatedOn: string | null;
}

// --- SLA ---

export interface SlaPolicyVM {
  id: number;
  name: string;
  firstResponseMinutes: number;
  resolutionMinutes: number;
  escalateOnBreach: boolean;
  escalateToAgentId: number | null;
  escalateToAgentName: string | null;
  escalateToGroupId: number | null;
  escalateToGroupName: string | null;
  isActive: boolean;
}

export interface SlaBreachLogVM {
  id: number;
  conversationId: number;
  conversationUid: string;
  policyName: string;
  breachType: string;
  breachedOn: string;
  isEscalated: boolean;
  escalatedToAgentName: string | null;
}

export interface SlaSummaryVM {
  totalConversations: number;
  withinSla: number;
  breached: number;
  compliancePercentage: number;
  avgFirstResponseMinutes: number;
  avgResolutionMinutes: number;
}

// --- Billing ---

export interface SubscriptionPlanVM {
  id: number;
  name: string;
  description: string;
  monthlyPrice: number;
  annualPrice: number;
  maxAgents: number;
  maxConversationsPerMonth: number;
  hasFacebookIntegration: boolean;
  hasWhatsAppIntegration: boolean;
  hasCsat: boolean;
  hasAutoAssignment: boolean;
  hasKnowledgeBase: boolean;
  hasSla: boolean;
  hasAnalytics: boolean;
  hasAuditLogs: boolean;
  sortOrder: number;
  isActive: boolean;
}

export interface OrganizationSubscriptionVM {
  id: number;
  planId: number;
  planName: string;
  status: string;
  billingCycle: string | null;
  startDate: string;
  endDate: string | null;
  trialEndsOn: string | null;
  isTrialUsed: boolean;
  amountPaid: number;
  currency: string | null;
}

export interface BillingHistoryVM {
  id: number;
  invoiceNumber: string;
  amount: number;
  currency: string;
  status: string;
  description: string;
  billingDate: string;
  paidOn: string | null;
  paymentMethod: string | null;
}

export interface UsageSummaryVM {
  planName: string;
  maxAgents: number;
  currentAgents: number;
  maxConversationsPerMonth: number;
  currentMonthConversations: number;
  trialEndsOn: string | null;
  subscriptionEndsOn: string | null;
  status: string;
  availableFeatures: string[];
}

export interface SubscribeRequestVM {
  planId: number;
  billingCycle: string;
  paymentMethod: string;
  externalPaymentId: string;
}

// --- Audit Log ---

export interface AuditLogVM {
  id: number;
  userId: number;
  userName: string;
  action: string;
  entityType: string;
  entityId: string;
  details: string;
  ipAddress: string;
  createdOn: string;
}

export interface AuditLogFilterVM {
  action?: string;
  entityType?: string;
  userId?: number;
  fromDate?: string;
  toDate?: string;
  pageNo: number;
  pageSize: number;
}

// --- Canned Responses ---

export interface CannedResponseVM {
  id: number;
  title: string;
  content: string;
  shortcut: string;
  categoryId: number | null;
  categoryName: string | null;
  isPersonal: boolean;
  isActive: boolean;
}

export interface CannedResponseCategoryVM {
  id: number;
  name: string;
}

// --- Conversation Tags ---

export interface ConversationTagVM {
  id: number;
  name: string;
  color: string;
}

export interface ConversationTagMappingVM {
  conversationId: number;
  tagId: number;
}

// --- CSAT ---

export interface CsatSurveyVM {
  id: number;
  conversationId: number;
  customerId: number;
  rating: number;
  comment: string;
  submittedOn: string;
}

export interface CsatSummaryVM {
  averageRating: number;
  totalResponses: number;
  ratingDistribution: { [key: number]: number };
}

// --- Auto-Assignment ---

export interface AutoAssignmentConfigVM {
  id: number;
  isEnabled: boolean;
  maxChatsPerAgent: number;
  assignmentMode: string;
}

// --- Transfer ---

export interface ConversationTransferVM {
  conversationId: number;
  toAgentId: number;
  toGroupId: number | null;
  note: string;
}

export interface TransferHistoryVM {
  id: number;
  conversationId: number;
  fromAgentName: string;
  toAgentName: string;
  toGroupName: string | null;
  note: string;
  transferredOn: string;
}
