using UnityEngine;

namespace ActionGameFramework.Health
{
	/// <summary>
	/// Damage collider - a collider based implementation of DamageZone
	/// </summary>
	[RequireComponent(typeof(Collider))]
	public class DamageCollider : DamageZone
	{
		static readonly ContactPoint[] s_Contacts = new ContactPoint[16];

		/// <summary>
		/// On collision enter, see if the colliding object has a Damager and then make the damageableBehaviour take damage
		/// </summary>
		/// <param name="c">The collider</param>
		protected void OnCollisionEnter(Collision c)
		{
			if (!c.gameObject.TryGetComponent(out Damager damager))
			{
				return;
			}
			LazyLoad();
			
			float scaledDamage = ScaleDamage(damager.damage);
			int contactCount = c.GetContacts(s_Contacts);
			Vector3 collisionPosition = ConvertContactsToPosition(s_Contacts, contactCount);
			damageableBehaviour.TakeDamage(scaledDamage, collisionPosition, damager.alignmentProvider);
			
			damager.HasDamaged(collisionPosition, damageableBehaviour.configuration.alignmentProvider);
		}

		/// <summary>
		/// Averages the contacts to get the position.
		/// </summary>
		/// <returns>The average position.</returns>
		/// <param name="contacts">Contacts.</param>
		protected Vector3 ConvertContactsToPosition(ContactPoint[] contacts)
		{
			return ConvertContactsToPosition(contacts, contacts != null ? contacts.Length : 0);
		}

		protected static Vector3 ConvertContactsToPosition(ContactPoint[] contacts, int length)
		{
			Vector3 output = Vector3.zero;
			if (length == 0)
			{
				return output;
			}

			for (int i = 0; i < length; i++)
			{
				output += contacts[i].point;
			}

			output /= length;
			return output;
		}
	}
}