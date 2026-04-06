import { CadastralAddressViewModel } from './CadastralAddressViewModel.js';
import { AddressTypeaheadController } from './AddressTypeaheadController.js';

const $ = window.jQuery;
const root = document.getElementById('cadastral-address-lookup-root');

const viewModel = new CadastralAddressViewModel();
ko.applyBindings(viewModel, root);

$(function () {
  const $input = $('#cadastral-address-input');
  new AddressTypeaheadController($, $input, viewModel).attach();
});
