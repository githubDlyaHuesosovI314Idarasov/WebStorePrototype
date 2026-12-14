import { VerificationChannel } from '../../interfaces/forms/verification-channel';

export interface PendingConfirmation {
  channel: VerificationChannel;
  target: string;
  code: string;
  savedAt: number;
}

const StorageKey = 'profile.pending-confirmation';
const MaxAgeMs = 15 * 60 * 1000;

function getStorage(): Storage | null {
  try {
    return typeof window === 'undefined' ? null : window.sessionStorage;
  } catch {
    return null;
  }
}

export function savePendingConfirmation(
  channel: VerificationChannel,
  target: string,
  code: string,
): void {
  const storage = getStorage();
  if (!storage) {
    return;
  }

  const value: PendingConfirmation = {
    channel,
    target,
    code,
    savedAt: Date.now(),
  };

  storage.setItem(StorageKey, JSON.stringify(value));
}

export function readPendingConfirmation(
  channel: VerificationChannel,
): PendingConfirmation | null {
  const storage = getStorage();
  if (!storage) {
    return null;
  }

  const raw = storage.getItem(StorageKey);
  if (!raw) {
    return null;
  }

  try {
    const value = JSON.parse(raw) as Partial<PendingConfirmation>;
    const savedChannel = value.channel;
    const target = value.target;
    const code = value.code;
    const savedAt = value.savedAt;

    const isValid =
      savedChannel === channel &&
      typeof target === 'string' &&
      typeof code === 'string' &&
      typeof savedAt === 'number';
    const isExpired = !isValid || Date.now() - savedAt > MaxAgeMs;

    if (!isValid || isExpired) {
      clearPendingConfirmation();
      return null;
    }

    return {
      channel: savedChannel,
      target,
      code,
      savedAt,
    };
  } catch {
    clearPendingConfirmation();
    return null;
  }
}

export function clearPendingConfirmation(): void {
  getStorage()?.removeItem(StorageKey);
}
