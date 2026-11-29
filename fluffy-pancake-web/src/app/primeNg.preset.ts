import { definePreset } from '@primeuix/themes';
import Aura from '@primeuix/themes/aura';

export const preset = definePreset(Aura, {
  components: {
    menubar: {
      root: {
        background: 'transparent',
        borderColor: 'transparent'
      },
      item: {
        focusBackground: 'transparent',
        activeBackground: 'transparent',
        label: {
          fontSize: 'inherit'
        }
      }
    }
  }
})
