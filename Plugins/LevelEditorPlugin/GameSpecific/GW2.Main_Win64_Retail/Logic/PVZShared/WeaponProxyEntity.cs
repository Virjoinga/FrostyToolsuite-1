using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WeaponProxyEntityData")]
	public class WeaponProxyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WeaponProxy";

		public WeaponProxyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

