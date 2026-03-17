using UniBet.DTOs;
using UniBet.Entities;
using UniBet.Interfaces.IRepositories;
using UniBet.Interfaces.IServices;

namespace UniBet.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository service)
    {
        _userRepository = service;
    }
    public User GetUserData(Guid Id)
    {
        throw new NotImplementedException();
    }
    public void Deposit(DepositDTO depositDTO)
    {
        try
        {
            if (depositDTO == null)
            {
                throw new Exception("Objeto de deposito invalido");
            }

            if (depositDTO.DepositAmount <= 0)
            {
                throw new Exception("Valor do deposito invalido");
            }
        
            User saveUser = _userRepository.FindById(depositDTO.UserId);

            if (saveUser == null)
            {
                throw new Exception("Coloca um usuario de verdade");
            }
        
            Deposit newDeposit = new Deposit();
            newDeposit.DepositAmount = depositDTO.DepositAmount;
            newDeposit.DepositType = depositDTO.DepositType;
            newDeposit.DateTime = DateTime.Now;
            newDeposit.UserId = depositDTO.UserId;
        
            // _depositRepository.Save(newDeposit);
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
        
    }
}