using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_Stayholm.Dtos.HouseDtos;
using MYA_Stayholm.Dtos.ReservationDtos;
using MYA_Stayholm.Entities;
using MYA_Stayholm.Services.Abstract;
using MYA_Stayholm.Settings;

namespace MYA_Stayholm.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;

        public ReservationService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _mapper = mapper;
        }
        public async Task CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var value = _mapper.Map<Reservation>(createReservationDto);
            await _reservationCollection.InsertOneAsync(value);
        }

        public async Task DeleteReservationAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(id);
        }

        public async Task<List<ResultReservationDto>> GetAllReservationAsync()
        {
            var values = await _reservationCollection.Find(x=>true).ToListAsync();
            return _mapper.Map<List<ResultReservationDto>>(values);

            
        }

        public async Task<GetByIdReservationDto> GetByIdReservationAsync(string id)
        {
            var value = await _reservationCollection.Find(x=>x.ReservationId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReservationDto>(value);

        }

        public async Task UpdateReservationAsync(UpdateReservationDto updateReservationDto)
        {
            var value = _mapper.Map<Reservation>(updateReservationDto);
            await _reservationCollection.FindOneAndReplaceAsync(x=>x.ReservationId==updateReservationDto.ReservationId,value);
        }
    }
}
