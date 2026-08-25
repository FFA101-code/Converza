using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Ticket;

namespace DataAccessLayer.ImplementRepository
{
    public class ChannelGroupRepository : IGenericRepository<ChannelGroupVM>
    {
        private converzaContext _context = null;
        public ChannelGroupRepository(converzaContext _context)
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

        public Task<ChannelGroupVM> FirstWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Insert(ChannelGroupVM entity)
        {
            if (entity != null)
            {
                Channel channel = new Channel();
                channel.Id = Guid.NewGuid().ToString();
                channel.Name = entity.Name;
                channel.Source = entity.Source;
                _context.Channels.Add(channel);
                await _context.SaveChangesAsync();
                return 1;
            }
            else
                return 0;
        }

        public Task<int> InsertRange(IEnumerable<ChannelGroupVM> entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ChannelGroupVM>> List()
        {
            List<ChannelGroupVM> channelGroupList = new List<ChannelGroupVM>();
            var channels = await _context.Channels.AsNoTracking().ToListAsync();
            if (channels.Count > 0) 
            {
                foreach (var channel in channels)
                {
                    ChannelGroupVM channelGroup = new ChannelGroupVM();
                    channelGroup.Id = channel.Id;
                    channelGroup.Name = channel.Name;
                    channelGroup.Source = channel.Source ?? 0;
                
                    channelGroupList.Add(channelGroup);
                }
            }
            
            return channelGroupList;
        }

        public Task<List<ChannelGroupVM>> ListWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Update(ChannelGroupVM entity)
        {
            var channelDetails = _context.Channels.Where(x => x.Id == entity.Id).FirstOrDefault();
            if (channelDetails != null)
            {

                channelDetails.Name = string.IsNullOrEmpty(entity.Name)?channelDetails.Name: entity.Name;
                channelDetails.Source = entity.Source == 0?channelDetails.Source:entity.Source;
                _context.Channels.Update(channelDetails);
                await _context.SaveChangesAsync();
                return 1;
            }
            else
                return 0;
        }

        public Task<int> UpdateRange(IEnumerable<ChannelGroupVM> entity)
        {
            throw new NotImplementedException();
        }
    }
}
