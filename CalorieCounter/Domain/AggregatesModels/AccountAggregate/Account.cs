using CalorieCounter.Domain.Common;

namespace CalorieCounter.Domain.AggregatesModels.AccountAggregate
{
    public class Account : Entity, IAggregateRoot
    {
        public string Login { get; private set; }
        public string Email { get; private set; }
        public byte[] PasswordHash { get; private set; }
        public byte[] PasswordSalt { get; private set; }
        public Guid UserId { get; private set; }

        public Account(Guid id, string login, string email, byte[] passwordHash, byte[] passwordSalt) : base(id) 
        {
            Login = login;
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
        }

        public void ChangePassword(byte[] newPasswordHash, byte[] newSalt)
        {
             
        }
    }
}
