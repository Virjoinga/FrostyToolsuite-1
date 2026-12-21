using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIDirectiveFireWeaponData")]
	public class AIDirectiveFireWeapon : AIDirective
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIDirectiveFireWeapon";

		public AIDirectiveFireWeapon(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

