using System.DirectoryServices;
using System.DirectoryServices.Protocols;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace web_api_license.Services
{
    public interface ILdapService
    {
        bool Authenticate(string username, string password);
        UserInfo GetUserInfo(string username);
        bool IsUserInGroup(string username, string groupName);
        List<string> GetUserGroups(string username);
    }

    public class UserInfo
    {
        public string Username { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Groups { get; set; } = new List<string>();
    }

    public class LdapService : ILdapService
    {
        private readonly string _ldapServer;
        private readonly string _ldapDomain;
        private readonly int _ldapPort;
        private readonly string _searchBase;

        public LdapService(IConfiguration configuration)
        {
            _ldapServer = configuration["LdapSettings:Server"] ?? "localhost";
            _ldapDomain = configuration["LdapSettings:Domain"] ?? "domain.local";
            _ldapPort = configuration.GetValue<int>("LdapSettings:Port", 389);
            _searchBase = configuration["LdapSettings:SearchBase"] ?? "DC=domain,DC=local";
        }

        public bool Authenticate(string username, string password)
        {
            try
            {
                using var connection = new LdapConnection(_ldapServer);
                var networkCredential = new NetworkCredential(username, password, _ldapDomain);
                connection.AuthType = AuthType.Ntlm;
                connection.Bind(networkCredential);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public UserInfo GetUserInfo(string username)
        {
            var userInfo = new UserInfo { Username = username };

            try
            {
                using var connection = new LdapConnection(_ldapServer);
                connection.AuthType = AuthType.Anonymous;

                var searchFilter = $"(&(objectClass=user)(sAMAccountName={username}))";
                var searchRequest = new SearchRequest(
                    _searchBase,
                    searchFilter,
                    SearchScope.Subtree,
                    new[] { "memberOf" }
                );

                var response = (SearchResponse)connection.SendRequest(searchRequest);

                if (response.Entries.Count > 0)
                {
                    var entry = response.Entries[0];
                    userInfo.DisplayName = GetAttributeValue(entry, "displayName");
                    userInfo.Email = GetAttributeValue(entry, "mail");
                    userInfo.Groups = GetUserGroupsFromEntry(entry);
                }
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                Console.WriteLine($"LDAP Error: {ex.Message}");
            }

            return userInfo;
        }

        public bool IsUserInGroup(string username, string groupName)
        {
            var groups = GetUserGroups(username);
            return groups.Contains(groupName, StringComparer.OrdinalIgnoreCase);
        }

        public List<string> GetUserGroups(string username)
        {
            try
            {
                using var connection = new LdapConnection(_ldapServer);
                connection.AuthType = AuthType.Anonymous;

                var searchFilter = $"(&(objectClass=user)(sAMAccountName={username}))";
                var searchRequest = new SearchRequest(
                    _searchBase,
                    searchFilter,
                    SearchScope.Subtree,
                    new[] { "memberOf" }
                );

                var response = (SearchResponse)connection.SendRequest(searchRequest);

                if (response.Entries.Count > 0)
                {
                    return GetUserGroupsFromEntry(response.Entries[0]);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LDAP Error: {ex.Message}");
            }

            return new List<string> { "Users" }; // Возвращаем стандартную роль, если группы не найдены
        }

        private List<string> GetUserGroupsFromEntry(SearchResultEntry entry)
        {
            var groups = new List<string>();

            if (entry.Attributes.Contains("memberOf"))
            {
                foreach (var groupDn in entry.Attributes["memberOf"].GetValues(typeof(string)))
                {
                    if (groupDn is string groupName)
                    {
                        // Извлекаем CN из DN
                        var cnMatch = System.Text.RegularExpressions.Regex.Match(
                            groupName, @"CN=([^,]+)");
                        if (cnMatch.Success)
                        {
                            groups.Add(cnMatch.Groups[1].Value);
                        }
                    }
                }
            }

            return groups;
        }

        private string GetAttributeValue(SearchResultEntry entry, string attributeName)
        {
            if (entry.Attributes.Contains(attributeName))
            {
                var values = entry.Attributes[attributeName].GetValues(typeof(string));
                return values.Length > 0 ? values[0] as string ?? string.Empty : string.Empty;
            }
            return string.Empty;
        }
    }
}