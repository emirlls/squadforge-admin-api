namespace SquadForge.MultiTenancy;

public static class MultiTenancyConsts
{
    /* Enable/disable multi-tenancy easily in a single point.
     * The module's aggregates implement IMultiTenant, so it can run in a multi-tenant host as well.
     */
    public const bool IsEnabled = false;
}
