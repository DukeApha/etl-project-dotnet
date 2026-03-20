using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TLProject.Application.Interfaces;

namespace TLProject.Application.Services
{
    public class ExtractionOrchestrator
    {
        private readonly IEnumerable<IExtractor> _extractors;

        public ExtractionOrchestrator(IEnumerable<IExtractor> extractors)
        {
            _extractors = extractors;
        }

        public async Task RunAsync()
        {
            foreach (var extractor in _extractors)
            {
                await extractor.ExtractAsync();
            }
        }
    }
}
