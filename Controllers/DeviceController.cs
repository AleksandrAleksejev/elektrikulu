using Elektrikulu.Data;
using Elektrikulu.Models;
using Microsoft.AspNetCore.Mvc;

namespace Elektrikulu.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DeviceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DeviceController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<Devices> GetDevices()
        {
            var devices = _context.Devices.ToList();
            return devices;
        }

        [HttpPost]
        public List<Devices> PostDevice([FromBody] Devices device)
        {
            _context.Devices.Add(device);
            _context.SaveChanges();
            return _context.Devices.ToList();
        }

        [HttpDelete("{id}")]
        public List<Devices> DeleteDevice(int id)
        {
            var device = _context.Devices.Find(id);

            if (device == null)
            {
                return _context.Devices.ToList();
            }

            _context.Devices.Remove(device);
            _context.SaveChanges();
            return _context.Devices.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Devices> GetDevice(int id)
        {
            var device = _context.Devices.Find(id);

            if (device == null)
            {
                return NotFound();
            }

            return device;
        }

        [HttpPut("{id}")]
        public ActionResult<List<Devices>> EditDevice(int id, [FromBody] Devices updatedDevice)
        {
            var device = _context.Devices.Find(id);

            if (device == null)
            {
                return NotFound();
            }

            device.Name = updatedDevice.Name;
            device.Watts = updatedDevice.Watts;

            _context.Devices.Update(device);
            _context.SaveChanges();

            return Ok(_context.Devices);
        }
        [HttpPost("/save-many-devices")]
        public ActionResult<List<Devices>> SaveManyDevices([FromBody] List<Devices> devices)
        {
            _context.Devices.AddRange(devices);
            _context.SaveChanges();

            return devices;
        }

    }
}