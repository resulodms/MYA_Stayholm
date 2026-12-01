using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_Stayholm.Dtos.HouseDtos;
using MYA_Stayholm.Entities;
using MYA_Stayholm.Services.Abstract;
using MYA_Stayholm.Settings;

namespace MYA_Stayholm.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public HouseService(IMapper mapper,IOptions<DatabaseSettings>mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var value = _mapper.Map<House>(createHouseDto); 
            await _houseCollection.InsertOneAsync(value);
        }

        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x=>x.HouseId==id);
            
        }

        public async Task<List<ResultHouseDto>> GetAllHouseAsync()
        {
            var values = await _houseCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(values);


        }

        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
            var value = await _houseCollection.Find(x=>x.HouseId==id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);

        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            var value = _mapper.Map<House>(updateHouseDto);
            await _houseCollection.FindOneAndReplaceAsync(x => x.HouseId == updateHouseDto.HouseId,value);
        }
    }
}
