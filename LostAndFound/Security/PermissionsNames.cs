namespace LostAndFound.Security
{

    public static class PermissionsNames
    {
        public const string ClaimType = "Permission";

        // LostItems
        public const string LostItemView = "LostItems.View";
        public const string LostItemCreate = "LostItems.Create";
        public const string LostItemEdit = "LostItems.Edit";
        public const string LostItemDelete = "LostItems.Delete";

        public const string LostItemAssignTags = "LostItems.AssignTags";

        // Categories
        public const string CategoryView = "Categories.View";
        public const string CategoryCreate = "Categories.Create";
        public const string CategoryEdit = "Categories.Edit";
        public const string CategoryDelete = "Categories.Delete";

        // Tags
        public const string TagView = "Tags.View";
        public const string TagCreate = "Tags.Create";
        public const string TagEdit = "Tags.Edit";
        public const string TagDelete = "Tags.Delete";

        // Users
        public const string UserView = "Users.View";
        public const string UserCreate = "Users.Create";
        public const string UserEdit = "Users.Edit";
        public const string UserDelete = "Users.Delete";


        //Roles
        public const string RoleView = "Roles.View";
        public const string RoleCreate = "Roles.Create";
        public const string RoleEdit = "Roles.Edit";
        public const string RoleDelete = "Roles.Delete";

        //permissions

        public const string PermissionView = "Permissions.View";
        public const string PermissionCreate = "Permissions.Create";
        public const string PermissionEdit = "Permissions.Edit";
        public const string PermissionDelete = "Permissions.Delete";

        // All Permissions (for AssignPermissions page)
        public static readonly string[] All =
        {
            LostItemView, LostItemCreate, LostItemEdit, LostItemDelete, LostItemAssignTags,
            CategoryView, CategoryCreate, CategoryEdit, CategoryDelete,
            TagView, TagCreate, TagEdit, TagDelete,
            UserView, UserCreate, UserEdit, UserDelete,
            RoleView, RoleCreate, RoleEdit, RoleDelete,
            PermissionView, PermissionCreate, PermissionEdit, PermissionDelete
        };
    }
}
