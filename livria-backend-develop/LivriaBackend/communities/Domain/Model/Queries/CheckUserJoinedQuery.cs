namespace LivriaBackend.communities.Domain.Model.Queries
{
    /// <summary>
    /// Consulta utilizada para verificar si un cliente de usuario específico es miembro de una comunidad específica.
    /// </summary>
    /// <param name="UserClientId">El ID del cliente de usuario a verificar.</param>
    /// <param name="CommunityId">El ID de la comunidad a verificar.</param>
    public record CheckUserJoinedQuery(int UserClientId, int CommunityId);
}