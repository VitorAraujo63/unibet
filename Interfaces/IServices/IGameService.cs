using UniBet.DTOs;
using UniBet.Entities;

namespace UniBet.Interfaces.IServices;

public interface IGameService
{
    public void createGame(GameDTO game);
    public void updateGame(int Id, GameDTO game);
    public void deleteGame(int Id);
    public List<Game> getAllGames();
    public Game getGameById(int Id);
}