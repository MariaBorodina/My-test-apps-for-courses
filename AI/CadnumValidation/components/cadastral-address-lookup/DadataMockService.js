/**
 * Mock подсказок адреса и кадастровых номеров (вместо прокси dadata.ru на этапе отладки).
 */
const MOCK_SUGGESTIONS = [
  {
    label: 'г Москва, ул Тверская, д 10',
    cadastralObject: '77:01:0001001:1001',
    cadastralLand: '77:01:0001001:1',
  },
  {
    label: 'г Москва, ул Тверская, д 12',
    cadastralObject: '77:01:0001001:1002',
    cadastralLand: '77:01:0001001:1',
  },
  {
    label: 'г Санкт-Петербург, Невский пр-кт, д 28',
    cadastralObject: '78:01:0002002:2002',
    cadastralLand: '78:01:0002002:5',
  },
  {
    label: 'г Казань, ул Баумана, д 58',
    cadastralObject: '16:01:0003003:3003',
    cadastralLand: '16:01:0003003:10',
  },
];

export class DadataMockService {
  /**
   * @param {string} query
   * @returns {Promise<Array<{ label: string, cadastralObject: string, cadastralLand: string }>>}
   */
  suggestAddresses(query) {
    const q = (query || '').toLowerCase().trim();
    if (!q) return Promise.resolve([]);

    const matches = MOCK_SUGGESTIONS.filter((row) =>
      row.label.toLowerCase().includes(q)
    );
    return Promise.resolve(matches);
  }
}
