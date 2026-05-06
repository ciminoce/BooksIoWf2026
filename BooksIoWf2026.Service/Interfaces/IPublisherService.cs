using BooksIoWf2026.Service.Common;
using BooksIoWf2026.Service.DTOs.Publisher;

namespace BooksIoWf2026.Service.Interfaces
{
    public interface IPublisherService
    {

        Result<List<PublisherListDto>> GetAll();
        Result<PublisherListDto> GetById(int id);
        Result<PublisherDetailsDto> GetDetails(int id);
        Result<PublisherUpdateDto> GetForUpdate(int id);
        Result Add(PublisherCreateDto publisher);
        Result Update(PublisherUpdateDto publisherDto);
        Result Delete(int publisherId);
        //void Delete(int id);
        //void Update(PublisherUpdateDto publisher);
        //void Add(PublisherAddDto publisher);
    }
}
