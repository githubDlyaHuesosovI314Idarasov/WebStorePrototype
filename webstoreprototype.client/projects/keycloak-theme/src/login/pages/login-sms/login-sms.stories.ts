import type { Meta, StoryObj } from '@storybook/angular';
import { decorators, KcPageStory } from '../../KcPageStory';

const meta: Meta<KcPageStory> = {
    title: 'login/login-sms.ftl',
    component: KcPageStory,
    decorators: decorators,
    globals: {
        pageId: 'login-sms.ftl'
    }
};

export default meta;
type Story = StoryObj<KcPageStory>;

export const Default: Story = {};

export const English: Story = {
    globals:{
        kcContext: {
            locale: {
                currentLanguageTag: "en"
            }
        }
    }
};

export const Ukranian: Story = {
    globals:{
        kcContext: {
            locale: {
                currentLanguageTag: "uk"
            }
        }
    }
};

export const WithAlert: Story = {
    globals:{
        kcContext: {
            auth: {
                attemptedUsername: 'max.mustermann@mail.com',
                showUsername: true
            },
            usernameHidden: true,
            message: {
                type: 'info',
                summary: 'Please re-authenticate to continue'
            }
        }
    }
}

