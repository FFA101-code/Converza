using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;

namespace DataAccessLayer.ImplementRepository 
{
    public class ChannelRepository : IGenericRepository<ChannelVM>
    {
        private converzaContext _context = null;
        public ChannelRepository(converzaContext _context)
        {
            this._context = _context;
        }
        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }
        
        public Task<int> DeleteRange(List<long> userIds)
        {
            throw new NotImplementedException();
        }

        public async Task<ChannelVM> FirstWithFilter(object Id)
        {
            ChannelVM Channel = new ChannelVM();
            var result = _context.Channels.Where(x => x.Id == (string)Id).FirstOrDefault();
            if (result != null)
            {
                Channel.Channelid = result.Id;
                
                Channel.Channelname = result.Name;
                Channel.Channelsource = result.Source;
            }
            return Channel;
        }

        public async Task<int> Insert(ChannelVM entity)
        {
            Models.Channel channel = new Models.Channel();

            channel.Id = Guid.NewGuid().ToString();
            channel.Name = entity.Channelname;
            channel.Source = entity.Channelsource;
            channel.ConfigId = entity.ConfigId;
           
            _context.Channels.AddRange(channel);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> InsertRange(IEnumerable<ChannelVM> entity)
        {
            List<ChannelVM> ChannelList = new List<ChannelVM>();

            if (entity != null)
            {

                foreach (var item in entity)
                {
                    Models.Channel channel = new Models.Channel();

                    channel.Id = Guid.NewGuid().ToString();
                    channel.Name = item.Channelname;
                    channel.Source = 1;
                    _context.Channels.AddRange(channel);
                    return await _context.SaveChangesAsync();

                }
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public Task<IEnumerable<ChannelVM>> List()
        {
            throw new NotImplementedException();
        }

        public Task<List<ChannelVM>> ListWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> Update(ChannelVM entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateRange(IEnumerable<ChannelVM> entity)
        {
            throw new NotImplementedException();
        }
    }
}
