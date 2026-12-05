using Library_BusinessLayer;
using Library_Utility;
using System;

namespace LibraryManagementSystem.GlobalClasses
{
    public static class clsGlobal
    {
        public enum enLoginMode { User = 1, Member = 2 }

        public static enLoginMode LoginMode { get; private set; }

        private static clsUser _CurrentUser;
        public static clsUser CurrentUser
        {
            get => _CurrentUser;
            set
            {
                _CurrentUser = value;
                if (value != null)
                {
                    LoginMode = enLoginMode.User;
                    _CurrentMember = null;
                }
            }
        }

        private static clsMember _CurrentMember;
        public static clsMember CurrentMember
        {
            get => _CurrentMember;
            set
            {
                _CurrentMember = value;
                if (value != null)
                {
                    LoginMode = enLoginMode.Member;
                    _CurrentUser = null;
                }
            }
        }

        public static void ClearCurrentSession()
        {
            _CurrentUser = null;
            _CurrentMember = null;
        }

        public static bool StorePersonCredentials(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return clsUtility.DeletePersonCredintialsFromRegistery(email, password);
            }

            return clsUtility.StorePersonCredintialsToRegistery(email, password);
        }

        public static bool GetStoredPersonCredentials(ref string email, ref string password)
        {
            return clsUtility.GetPersonCredintialsFromRegistery(ref email, ref password);
        }
    }
}