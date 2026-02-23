using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Service;
using Shop.Domain.UserAgg.ValueObject;


namespace Shop.Domain.UserAgg
{
    public class User : AggregateRoot
    {
        private User()
        {

        }
        public User(string fullName, PhoneNumber phoneNumber, string email, string password
            , IUserDomainService service)
        {
            Guard(fullName, phoneNumber, email, password);

            if (service.IsEmailExist(email))
                throw new InvalidDomainDataException("ایمیل تکراری است");

            if (service.IsEmailExist(phoneNumber.Value))
                throw new InvalidDomainDataException("شماره تلفن تکراری است");

            FullName = fullName;
            PhoneNumber = phoneNumber;
            Email = email;
            Password = password;
            AvatorName = "Default.jpg";
            IsActive = true;
            Addresses = new List<UserAddress>();
            Roles = new List<UserRole>();
        }

        public string FullName { get; private set; }
        public PhoneNumber PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public string AvatorName { get; private set; }
        public bool IsActive { get; private set; }

        public List<UserAddress> Addresses { get; }
        public List<UserRole> Roles { get; }


        public void Edit(string fullName, PhoneNumber phoneNumber, string email, string password
            , string avatorName, IUserDomainService service)
        {
            Guard(fullName, phoneNumber, email, password);

            if (email != Email)
                if (service.IsEmailExist(email))
                    throw new InvalidDomainDataException("ایمیل تکراری است");

            if (phoneNumber != PhoneNumber)
                if (service.IsPhoneNumberExist(phoneNumber.Value))
                    throw new InvalidDomainDataException("شماره تلفن تکراری است");

            if (avatorName != AvatorName)
                AvatorName = avatorName;

            FullName = fullName.Trim();
            PhoneNumber = phoneNumber;
            Email = email.Trim();
            Password = password.Trim();
        }
        public void ChangePassword(string newPass)
        {
            NullOrEmptyDomainDataException.CheckString(newPass, "رمز عبور");
            Password = newPass;
        }
        public void SetAvatar(string avatarName)
        {
            NullOrEmptyDomainDataException.CheckString(avatarName, "عکس");
            AvatorName = avatarName;
        }

        public void AddAddress(UserAddress address)
        {   
            if (!Addresses.Any())
                address.ActiveAddress = true;
            Addresses.Add(address);
        }
        public void EditAddress(UserAddress address)
        {
            var oldAddress = Addresses.FirstOrDefault(x => x.Id == address.Id);

            if (oldAddress == null)
                throw new InvalidDomainDataException("آدرس پیدا نشد");
            
            Addresses.Remove(oldAddress);
            Addresses.Add(address);

        }
        public void DeleteAddress(int addressId)
        {
            var address = Addresses.FirstOrDefault(x => x.Id == addressId);
            if (address == null)
                return;
            Addresses.Remove(address);
        }
        public void SetActiveAddress(int addressId)
        {
            var currentAddress = Addresses.FirstOrDefault(x => x.Id == addressId);
            if (currentAddress == null)
                throw new NullOrEmptyDomainDataException("آدرس پیدا نشد");
            Addresses.ForEach(a => a.SetDeActive());
            currentAddress.SetDeActive();
        }

        public void SetRoles(List<UserRole> roles)
        {
            Roles.Clear();
            roles.ForEach(x => x.UserId = Id);
            Roles.AddRange(roles);
        }

        public static User Register(PhoneNumber phoneNumber, string password, IUserDomainService service)
        {
            return new User("", phoneNumber, "", password, service);
        }
        public void Guard(string fullName, PhoneNumber phoneNumber, string email, string password)
        {
            NullOrEmptyDomainDataException.CheckString(fullName, "نام خوانوادگی");
            NullOrEmptyDomainDataException.CheckString(password, "رمزعبور");
            NullOrEmptyDomainDataException.CheckString(email, "رمزعبور");
            NullOrEmptyDomainDataException.CheckString(phoneNumber.Value, "رمزعبور");

            if (phoneNumber.Value.Length != 11)
                throw new InvalidDomainDataException("شماره تلفن نامعتبر است");
            if (!email.IsValidEmail())
                throw new InvalidDomainDataException("ایمیل نامعتبر است");


        }
    }
}
