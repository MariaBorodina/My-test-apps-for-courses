/**
 * Связка Bootstrap 2 typeahead (jQuery) с Knockout view model.
 * Хранит последний набор подсказок, чтобы по выбранной строке найти кадастровые номера.
 */
export class AddressTypeaheadController {
  /**
   * @param {JQueryStatic} $
   * @param {JQuery} $input
   * @param {import('./CadastralAddressViewModel.js').CadastralAddressViewModel} viewModel
   */
  constructor($, $input, viewModel) {
    this._$ = $;
    this._$input = $input;
    this._viewModel = viewModel;
    /** @type {Array<{ label: string, cadastralObject?: string, cadastralLand?: string }>} */
    this._lastItems = [];
  }

  attach() {
    const self = this;
    const $ = self._$;

    self._$input.typeahead({
      source(query, process) {
        self._viewModel.suggestionService
          .suggestAddresses(query)
          .then((items) => {
            self._lastItems = items || [];
            process(self._lastItems.map((i) => i.label));
          })
          .catch(() => process([]));
      },
      updater(item) {
        const found = self._lastItems.filter((i) => i.label === item)[0];
        if (found) self._viewModel.applySuggestion(found);
        return item;
      },
    });
  }
}
